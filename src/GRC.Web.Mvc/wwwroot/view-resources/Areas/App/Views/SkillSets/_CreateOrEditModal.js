(function ($) {
    app.modals.CreateOrEditSkillSetModal = function () {

        var _skillSetsService = abp.services.app.skillSets;

        var _modalManager;
        var _$skillSetInformationForm = null;

        $(document).on('change', 'input:radio[name="trainTo"]', function (e) {
            debugger
            var id = this.value;
            if (id == 2) {
                $("#role").show();
                $("#designation").hide();
                $("#company").hide();

            }
            else if (id == 3)
            {
                $("#role").hide();
                $("#designation").show();
                $("#company").hide();
            }
            else {
                $("#role").hide();
                $("#designation").hide();
                $("#company").show();
            }


        });

       
		
        function formatState(state) {
            debugger;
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

        //debugger;
        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState

        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetInformationForm = _modalManager.getModal().find('form[name=SkillSetInformationsForm]');
            _$skillSetInformationForm.validate();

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
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                allowClear: true,
                              //  dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }

                    });
                    //modal.find('.aprrover').removeClass('select2-hidden-accessible');
                    //modal.find('.select2-container').remove();
                    //var name = $(this).find('select')[0].name;
                    // modal.find(".aprrover").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});
                    //modal.find(".aprrover[name='" + name + "']").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});

                    modal.find('[data-toggle="tooltip"]').tooltip()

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
        };

		  

        this.save = function () {
            if (!_$skillSetInformationForm.valid()) {
                return;
            }

            

            var skillSet = _$skillSetInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillSetsService.createOrEdit(
				skillSet
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillSetModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);