ï»¿(function ($) {
    var imageGlobal;
    app.modals.CreateOrEditSkillSetModal = function () {

        var _skillSetsService = abp.services.app.skillSets;
        debugger
        var _modalManager;
        var _$skillSetInformationForm = null;

        $(document).on('change', 'input:radio[name="trainTo"]', function (e) {
            debugger
            var id = this.value;
            if (id == 4) {
                $("#department").show();
                $("#designation").hide();
                $("#company").hide();

            }
            else if (id == 3)
            {
                $("#department").hide();
                $("#designation").show();
                $("#company").hide();
            }
            else {
                $("#department").hide();
                $("#designation").hide();
                $("#company").show();
                        $('#SkillSetUserID').find('option').prop('selected', 'selected').end().trigger('change');

            }


        });


        $(document).on('change', '#competencyMatrixId', function (e) {
            $("#SkillSet_Target").val((this.value - 1));
            debugger;

            if (this.value == 1) {
                $("#SkillSet_Target").css({ "background":"rgb(167,166,167)","color":"white"});
            }
            else if (this.value == 2) {
                $("#SkillSet_Target").css({"background":"rgb(181,7,7)","color":"white"});
            }
            else if (this.value == 3) {
                $("#SkillSet_Target").css({"background": "rgb(233,144,19)","color": "white" });
            }
            else if (this.value == 4) {
                $("#SkillSet_Target").css({ "background": "rgb(98,195,46)", "color": "white" });
            }
            else {
                $("#SkillSet_Target").css({ "background": "rgb(106,50,156)", "color": "white" });

            }
         });

        $(document).on('change', '#competencyMatrixId1', function (e) {
            $("#SkillSet_Target1").val((this.value - 1));
            debugger;

            if (this.value == 1) {
                $("#SkillSet_Target1").css({ "background": "rgb(167,166,167)", "color": "white" });
            }
            else if (this.value == 2) {
                $("#SkillSet_Target1").css({ "background": "rgb(181,7,7)", "color": "white" });
            }
            else if (this.value == 3) {
                $("#SkillSet_Target1").css({ "background": "rgb(233,144,19)", "color": "white" });
            }
            else if (this.value == 4) {
                $("#SkillSet_Target1").css({ "background": "rgb(98,195,46)", "color": "white" });
            }
            else {
                $("#SkillSet_Target1").css({ "background": "rgb(106,50,156)", "color": "white" });

            }
        });

		
        function formatState(item) {
            if (typeof item.children != 'undefined') {

                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function () {
                    // Select all optgroup child if there aren't, else deselect all
                    $('#SkillSetDesignationUserID').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#SkillSetDesignationUserID').change();
                    $('#SkillSetDesignationUserID').select2('close');
                });

                // Hover events to properly manage display 
                el.mouseover(function () {
                    $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
                });
                el.hover(function () {
                    el.addClass('my_select2_optgroup_hovered');
                }, function () {
                    el.removeClass('my_select2_optgroup_hovered');
                });
                return el;
            }
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;
            debugger
            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }
        function formatState3(item) {
            if (typeof item.children != 'undefined') {
                debugger
                var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
                // My optgroup element
                var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

                // Click event
                el.click(function () {
                    // Select all optgroup child if there aren't, else deselect all
                    $('#SkillSetDepartmentUserID').find('optgroup[label="' + $(this).text() + '"] option').prop(
                        'selected',
                        $(item.element).find('option').length - $(item.element).find('option:selected').length
                    );
                    // Trigger change event + close dropdown
                    $('#SkillSetDepartmentUserID').change();
                    $('#SkillSetDepartmentUserID').select2('close');
                });

                // Hover events to properly manage display 
                el.mouseover(function () {
                    $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
                });
                el.hover(function () {
                    el.addClass('my_select2_optgroup_hovered');
                }, function () {
                    el.removeClass('my_select2_optgroup_hovered');
                });
                return el;
            }
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }
         function formatState2(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId;
                if (state.id == 1) {
                    profileId = '<span><span style="background-color: rgb(167,166,167);color: white" class="badge1 mr-1">0</span> ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span> <span style="background-color: rgb(181,7,7);color: white" class="badge1 mr-1">1</span>' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span> <span style="background-color: rgb(233,144,19);color: white" class="badge1 mr-1">2</span>' + state.text + '</span>'

                }
                else if (state.id == 4) {
                    profileId = '<span> <span style="background-color: rgb(98,195,46);color: white" class="badge1 mr-1">3</span>' + state.text + '</span>'

                }
                else if (state.id == 5) {
                    profileId = '<span> <span style="background-color: rgb(106,50,156);color: white" class="badge1 mr-1">4</span>' + state.text + '</span>'

                }
               
               

                var $state = $(
                    profileId
                );
                return $state;

            }
        function formatState4(item) {
        
            if (!item.id) {
                return item.text;
            }
            var profileId = (item.element.title == "" ? null : item.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
            );
            return $state;

        }

        //debugger;
        $("#SkillSetDepartmentUserID").select2({
            templateResult: formatState3,
            templateSelection: formatState3

        });
        $("#SkillSetDesignationUserID").select2({
            templateResult: formatState,
            templateSelection: formatState

        });
        $("#SkillSetUserID").select2({
            templateResult: formatState4,
            templateSelection: formatState4

        });
        $("#competencyMatrixId1").select2({
            templateResult: formatState2,
            templateSelection: formatState2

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

            modal.find('#organization_UnitIds').select2({
                placeholder: "Select Company",
                allowClear: false,
                width: 'resolve'
            });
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
         //  var Role=[];
           var User=[];
            if ($("input[type='radio'][name='trainTo']:checked").val() == "4") {

                 $("#SkillSetDepartmentUserID :selected").each(function () {
                  
                     User.push(this.value);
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
                if (skillSet.Repeated[i].trainingId != "")
                   SkillsetTraining.push(json);
                }
			// skillSet.Role=Role;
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
      
         $(document).on('change', '#organization_UnitIds', function (e) {
            debugger
            var selectedValues = $(this).val();
            var selectedIds = $(this).find('option:selected').map(function () {
                return this.id;
            }).get();
             var companyId = selectedValues ? selectedValues.join(', ') : '';

            abp.ajax({
                url: abp.appPath + 'App/SkillSets/GetDataCompany',
                type: 'GET',
                data: {companyId: companyId },
                contentType: 'application/json',
                success: function (response) {

                    debugger
                    var $listBoxUser = $('#SkillSetUserID');
                    var $listBoxDepartment = $('#SkillSetDepartmentUserID');
                    var $listBox = $('#SkillSetDesignationUserID');
                    $listBoxUser.empty();
                    $listBox.empty();
                    $listBoxDepartment.empty();
                    var users = response.skillSetUserList;
                    var groupedUsersDepartment = response.skillSetUserList;
                    var groupedUsers = response.skillSetUserListByDesignation;

                    $.each(groupedUsers, function (index, item) {
                        var option = new Option(item.text, item.value);
                        if (item.Disabled) {
                            option.disabled = true; 
                        }
                        
                        if (item.group && item.group.name) {
                            var $optgroup = $('#SkillSetDesignationUserID optgroup[label="' + item.group.name + '"]');
                            if ($optgroup.length === 0) {
                                $listBox.append('<optgroup label="' + item.group.name + '"></optgroup>');
                                $optgroup = $('#SkillSetDesignationUserID optgroup[label="' + item.group.name + '"]');  // Re-select the new optgroup after appending
                            }
                            $optgroup.append(option); 
                        } else {
                            $listBox.append(option); 
                        }
                    });
                    
                    $.each(groupedUsersDepartment, function (index, dep) {
                        var option = new Option(dep.text, dep.value);
                        if (dep.Disabled) {
                            option.disabled = true;
                        }
                        if (dep.group && dep.group.name) {
                            var $optgroup = $('#SkillSetDepartmentUserID optgroup[label="' + dep.group.name + '"]');
                            if ($optgroup.length === 0) {
                                $listBoxDepartment.append('<optgroup label="' + dep.group.name + '"></optgroup>');
                                $optgroup = $('#SkillSetDepartmentUserID optgroup[label="' + dep.group.name + '"]');  // Re-select the new optgroup after appending
                            }
                            $optgroup.append(option);
                        } else {
                            $listBoxDepartment.append(option);
                        }
                    });
                    $.each(users, function (index, companyUser) {
                        var option = new Option(companyUser.text, companyUser.value);
                        if (companyUser.Disabled) {
                            option.disabled = true;
                        }
                       $listBoxUser.append(option);
                    });
                    // Initialize Select2 with templates for images
                    function formatOption(dep) {
                        debugger
                        if (!dep.id) {
                            return dep.text;
                        }
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + dep.id;
                        var $dep = $(
                            '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" style="width: 20px; height: 20px; margin-right: 8px;" />' +
                            dep.text + '</span>'
                        );
                        return $dep;
                    }

                    $listBox.select2({
                        templateResult: formatOption,
                        templateSelection: formatOption,
                        escapeMarkup: function (markup) {
                            return markup; // Allow HTML
                        }
                    });

                    $listBoxDepartment.select2({
                        templateResult: formatOption,
                        templateSelection: formatOption,
                        escapeMarkup: function (markup) {
                            return markup;
                        }
                    });

                    $listBoxUser.select2({
                        templateResult: formatOption,
                        templateSelection: formatOption,
                        escapeMarkup: function (markup) {
                            return markup;
                        }
                    });
                    $("#SkillSetDepartmentUserID").select2({
                        templateResult: formatState3,
                        templateSelection: formatState3

                    });
                    $("#SkillSetDesignationUserID").select2({
                        templateResult: formatState,
                        templateSelection: formatState

                    });
                    //$listBox.select2();
                    //$listBoxDepartment.select2();
                    //$listBoxUser.select2();
                    //$listBox.trigger('change');
                    //$listBoxDepartment.trigger('change');
                    //$listBoxUser.trigger('change');
                    //abp.notify.success('Successfully fetched data');
                },
                error: function (xhr, status, error) {
                    abp.notify.error("Error: " + error);
                }
            });
         });
//$("#organization_UnitIds").select2({
        //    tags: true,
        //    tokenSeparators: [','],
        //    createTag: function (params) {
        //        var term = params.term;
        //        debugger;
        //        var $element = $(this.$element); // Get the current Select2 element 
        //        var elementId = $element.attr('id'); // Get the ID of the Select2 element
        //        // Check if the term contains an '@' symbol  
        //        if (term.indexOf('@') !== -1) {
        //            // Remove the '@' symbol from the term  
        //            var cleanTerm = term.replace('@', '');

        //            // Get the select2 element's ID 
        //            // Check if the term already exists in the options of the current select2 element
        //            var exists = false;
        //            $("#" + elementId + " option").each(function () {
        //                if ($.trim($(this).text()) === cleanTerm) {
        //                    exists = true; return false; // Exit the loop
        //                }
        //            }); // Return null if the term already exists to avoid duplication 
        //            if (exists) { return null; }
        //            // Return the cleaned term as the new tag  
        //            return {
        //                id: cleanTerm,
        //                text: cleanTerm
        //            };
        //        }

        //        // Return null to disable tag creation if '@' is not present  
        //        return null;
        //    }

        //});        
        // Function to remove duplicates from select options 
        //function removeDuplicates(selectElement) {
        //    debugger;
        //    var selectedOptions = []; $(selectElement).find('option').each(function () {
        //        var optionText = $.trim($(this).text()).toLowerCase(); if (selectedOptions.indexOf(optionText) > -1) {
        //            $(this).remove(); // Remove the duplicate option 
        //        } else {
        //            selectedOptions.push(optionText); // Add to the list of selected options 
        //        }
        //    });
        //} // Initial removal of duplicates in all select2 elements 
        //$("#organization_UnitIds").on("select2:select", function (e) {
        //    debugger
        //    removeDuplicates(this);
        //});
        //if (preselectedWNTags != null) {
        //    preselectedWNTags.forEach(function (tag) {
        //        var option = new Option(tag, tag, true, true);
        //        $('#organization_UnitIds').append(option).trigger('change');
        //    });
        //}

    };

})(jQuery);