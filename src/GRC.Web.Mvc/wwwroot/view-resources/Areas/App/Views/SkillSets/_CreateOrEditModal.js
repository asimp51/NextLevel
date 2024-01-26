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
                        $('#SkillSetUserID').find('option').prop('selected', 'selected').end().trigger('change');

            }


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

         function formatState2(state) {
                if (!state.id) {
                    return state.text;
                }
                debugger;
                var profileId;
                if (state.id == 1) {
                    profileId = '<span><i style="color: rgb(167,166,167)" class="fas fa-flag mr-1"></i> ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span> <i style="color: rgb(181,7,7)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span> <i style="color: rgb(233,144,19)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 4) {
                    profileId = '<span> <i style="color: rgb(98,195,46)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 5) {
                    profileId = '<span> <i style="color: rgb(106,50,156)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
               
               

                var $state = $(
                    profileId
                );
                return $state;

            }

        //debugger;
        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
         $("#competencyMatrixId").select2({
            templateResult: formatState2,
            templateSelection: formatState2

        });
         $("#title").select2({
              tags: true,
                allowClear: true,
                minimumInputLength: 1,
             //  insertTag: function (data, tag) {
            //  // Insert the tag at the end of the results
            //   data.push(tag);
           //    }
            createTag: function (params) {
          var term = $.trim(params.term);
           abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                         if (term === '') {
            return null;
          }

          return {
            id: term,
            text: term 
          };
                      
                    }
                }
            );
         
        },
                      ajax: {
                        url: abp.appPath + "App/SkillSets/GetSkillSet",
                        dataType: 'json',
                        data: function (params) {
                           debugger;
                             return {
                                      search: params.term, // search term
                                    };
                                 },
                       processResults: function (data) {
                           debugger
                                      return {
                                       results: data
                                            };
                                          },
                     //   success: function (response) {
                   // }
                      //   processResults: function (data) {
    //  // Transforms the top-level key of the response object from 'items' to 'results'
    //  return {
    //    results: data.items
    //  };
    // Additional AJAX parameters go here; see the end of this chapter for the full code of this example
  }
            
        });
         $("#SkillSetRoleUserID").select2()
           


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

                     el = Math.random();//parseInt(el);
                    $(this).find("#SkillSetId").attr("id", "");

                  //  $(this).find(".custom-checkbox").find("input[class='custom-control-input'").attr('id', "checkmeout" + el);
                  //  $(this).find(".custom-checkbox").find("label[class='custom-control-label'").attr('for', "checkmeout" + el);
                  //  $(this).find(".custom-checkbox").find("input[class='custom-control-input'").prop('disabled', false);

                    $(this).find("input*[id*='customRadio3']").attr('id', "customRadio3" + (el));
                    $(this).find("label*[for*='customRadio3']").attr('for', "customRadio3" + (el));
                    $(this).find("input*[id*='customRadio4']").attr('id', "customRadio4" + (el));
                    $(this).find("label*[for*='customRadio4']").attr('for', "customRadio4" + (el));
                   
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

            debugger;

            var skillSet = _$skillSetInformationForm.serializeFormToObject();
           var Role=[];
           var User=[];
            if ($("input[type='radio'][name='trainTo']:checked").val() == "2") {

                 $("#SkillSetRoleUserID :selected").each(function () {
                  
                    Role.push(this.value);
                });
                }
                else if ($("input[type='radio'][name='trainTo']:checked").val() == "1") {
                
                     $("#SkillSetUserID :selected").each(function () {
                  
                    User.push(this.value);
                });
                }
                else
                {
                     $("#SkillSetDesignationUserID :selected").each(function () {
                  
                    User.push(this.value);
                });

                }

             SkillsetTraining = [];
            for (i in skillSet.Repeated) {
                var json = {};
                json["Id"] = skillSet.Repeated[i].SkillSetTrainigId || '0';
                json["TrainingId"] = skillSet.Repeated[i].trainingId;
                json["IsRequired"] = skillSet.Repeated[i].isRequired;
                //if (riskHazard.Repeated1[i].description != "")
                   SkillsetTraining.push(json);
                }
			 skillSet.Role=Role;
             skillSet.User=User;
             skillSet.SkillsetTraining=SkillsetTraining;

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