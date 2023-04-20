(function ($) {
    app.modals.CreateOrEditProjectFileModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;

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

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var modalId = _modalManager.getModalId();

            modal.find("input[name='moveAfter']").on('change', function (event, state) {
                debugger;
                if (event.target.checked) {
                    $("#ProjectFile_MoveAfterId").show();
                }
                else {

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

                show: function () {
                    $(this).slideDown();
                    //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");

                    debugger;
                    modal.find('.aprrover').each(function (index) {
                        $(this).removeAttr('id');
                        $(this).select2({
                            placeholder: "select user",
                            allowClear: true,
                            dropdownParent: $('#' + modalId),
                            templateResult: formatState,
                            templateSelection: formatState
                        });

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
                    var id = "";
                    if ($(this).find("input").length != 0) {
                        id = $(this).find("input").val();
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    //_meetingAgendasService.delete({
                                    //    id: id
                                    //}).done(function () {
                                    //    $(this).slideUp(deleteElement);
                                    //    abp.event.trigger('app.createOrEditMeetingAgendaModalSaved');

                                    //    abp.notify.success(app.localize('SuccessfullyDeleted'));

                                    //});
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
                        $(this).select2({
                            placeholder: "select user",
                            allowClear: true,
                            dropdownParent: $('#' + modalId),
                            templateResult: formatState,
                            templateSelection: formatState
                        });

                    });
                }
            });
            _$projectFileInformationForm = _modalManager.getModal().find('form[name=ProjectFileInformationsForm]');
            _$projectFileInformationForm.validate();
            debugger;
        //    $("span[id=MyApprovalMenu]").after('<span class="dl-ref bg-primary-500 hidden-nav-function-minify hidden-nav-function-top">7,500+</span>');
            

        };

        $('#OpenProjectLookupTableButton').click(function () {
            debugger;
            var projectFile = _$projectFileInformationForm.serializeFormToObject();

            _transferFileModal.open({ id: projectFile.projectId, Type: projectFile.type }, function (data) {
                debugger
                _$projectFileInformationForm.find('input[name=MoveAfterName]').val(data.displayName);
                _$projectFileInformationForm.find('input[name=MoveAfterId]').val(data.id);
            });
        });
        $(document).on("click", ".subfolder", function (event) {
            event.stopImmediatePropagation()
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Projects/TransferFileSub",
                datatype: 'html',
                async: true,
                data: { id: this.id, Type: 2  },
                success: function (response) {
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
            $.each(projectFile.Repeated, function (i, val) {
                
                console.log(val.Approvees);
                Approvers.push(val.Approvees);
            });
            projectFile.Approvers = Approvers
           // abp.ui.setBusy();

			 _modalManager.setBusy(true);
			 _projectFilesService.update(
				projectFile
			 ).done(function () {
                 abp.notify.info(app.localize('SavedSuccessfully'));
                 $(".approval").text(app.localize('ViewApprovalWorkflow'))
                 $("#start").hide()
                 $("#startAndcancel").show()
                 abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
               _modalManager.close();

			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };


    };
})(jQuery);