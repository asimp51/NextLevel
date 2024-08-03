(function ($) {
    app.modals.CreateOrEditTaskModal = function () {
        var _todolistsService = abp.services.app.todolists;

        var _modalManager;
        var _$todolistInformationForm = null;

        var _AgendaTaskuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaTasks/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_AgendaTaskUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            debugger;
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L',
            });

              var _viewActionPlanModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/GetActionPlanModal',
            modalClass: 'ViewActionPlanModal'
        });
          
              var newElement;
                      $(document).on("click",".AIbutton", function (e) {
             //   abp.ui.setBusy();
                                                   data=[];

                var id = this.id;
                var MasterId= $(this).attr("data-id")

                _viewActionPlanModal.open({MasterId: MasterId});


                e.stopImmediatePropagation();
                  var source = new EventSource(abp.appPath + "App/Objectives/GetActionPlan?Task="+id);
       
       source.onmessage = function (event) {
            debugger;
           if (event.data == "lengthC" || event.data == 'lengthC' || event.data == "stopC" || event.data == 'stopC') {
                    source.close(); // stop retry
    }
                                debugger;
                                              var eventList = document.getElementById("actionplan");

                                if($.isNumeric(event.data))
                        {
                              let   linebreak = document.createElement("br");
                                                        eventList.appendChild(linebreak);

                                div = document.createElement('div');
                           
                                               div.classList.add('custom-control','custom-checkbox');
                                           eventList.appendChild(div);
                             let checkbox = document.createElement('input');
                                  checkbox.classList.add('custom-control-input','form-check-input');
 
            // Assigning the attributes to created checkbox
            checkbox.type = "checkbox";
            checkbox.name = "name";
            checkbox.value = event.data;
            checkbox.id = "default"+event.data;
               div.appendChild(checkbox);

                                 newElement = document.createElement("label");
                                                  newElement.setAttribute("for", "default"+event.data);
                                                                                               newElement.classList.add('custom-control-label');

               if(!$.isNumeric(event.data) && event.data != "." && event.data != ' "' )
{
  newElement.textContent = `${event.data}`;
  div.appendChild(newElement);
}

            // document.getElementById('actionplan').innerHTML += event.data;
                        }
                        else{
               if(!$.isNumeric(event.data) && event.data != "." && event.data != ' "' )
                newElement.textContent += `${event.data}`;
                else
                  div.appendChild(newElement);

                        }

                        }

  
     
         
            });

    $(document).on('change', ".form-check-input", function (e) {
       debugger
                       e.stopImmediatePropagation();
 if(this.checked)
            {
                    var currentRow=$(this).closest("div"); 
                    var col3=currentRow.find("label").text(); // get current row 3rd TD
                     let task = {
                        ParentId: $("#MasterId").val(),
                        Title:col3, 
                        MasterRecordId: $("#MasterId").val(),
                       // ModuleId: $('#ModuleId').val(),
                         AssignedTo: abp.session.userId,
                        Status: 1                     
                     };
                    data.push(task)
            }
            else{
                 var currentRow=$(this).closest("div"); 
                    var col3=currentRow.find("label").text(); // get current row 3rd TD
                     let task = {
                        ParentId: $("#MasterId").val(),
                        Title:col3, 
                        MasterRecordId: $("#MasterId").val(),
                         ModuleId: $('#ModuleId').val(),
                         AssignedTo: abp.session.userId,
                        Status: 1                     
                     };
                    data.pop(task)
            }
          
        });
           $(document).on('click', ".save-plan", function (e) {
        debugger
                abp.ui.setBusy();
                              e.stopImmediatePropagation();
_todolistsService.createList(data).done(function () {
    _viewActionPlanModal.close();
    abp.event.trigger('app.UpdateTodoVC', { TaskId: $("#MasterId").val(), ModuleId: $('#ModuleId').val() });
                             abp.event.trigger('app.updateDatatable' + $("#MasterId").val());
                                             

                                            }).always(function () {

                                            });
              
        });

            //modal.find(".Prog").ionRangeSlider({
            //    min: 0,
            //    max: 100,
            //    // from: 550
            //    grid: true,
            //    prefix: "%"
            //});

            _$todolistInformationForm = _modalManager.getModal().find('form[name=TodolistInformationsForm]');
            _$todolistInformationForm.validate();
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
            modal.find(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState,
                dropdownParent: $('#' + modalId)

            });


            function formatState1(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId;
                if (state.id == 1) {
                     profileId = '<span>🆕 ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span>🏃‍ ' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span>🚩 ' + state.text + '</span>'

                }
                else if (state.id == 4) {
                    profileId = '<span>✅  ' + state.text + '</span>'

                }
                
                var $state = $(
                    profileId
                );
                return $state;

            }

            modal.find(".status-input").select2({
                templateResult: formatState1,
                templateSelection: formatState1,
                dropdownParent: $('#' + modalId)

            });

            function formatState2(state) {
                if (!state.id) {
                    return state.text;
                }
                debugger;
                var profileId;
                if (state.id == 1) {
                    profileId = '<span><i style="color: rgb(216, 216, 216)" class="fas fa-flag mr-1"></i> ' + state.text + '</span>'

                }
                else if (state.id == 2) {
                    profileId = '<span> <i style="color: rgb(111, 221, 255)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 3) {
                    profileId = '<span> <i style="color: rgb(255, 204, 0)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
                else if (state.id == 4) {
                    profileId = '<span> <i style="color: rgb(245, 0, 0)" class="fas fa-flag mr-1"></i>' + state.text + '</span>'

                }
               
               

                var $state = $(
                    profileId
                );
                return $state;

            }

            modal.find(".priority-input").select2({
                templateResult: formatState2,
                templateSelection: formatState2,
                dropdownParent: $('#' + modalId)
            });
        };
        $(document).on("click", ".addKR", function (e) {
            debugger;
            e.stopImmediatePropagation();
            var ModuleId = $('#ModuleId').val();
            var Id = this.id;
            _todolistsService.createOrEdit({
                ParentId: this.id,
                MasterRecordId: this.id,
                ModuleId: $('#ModuleId').val(),
                Title: $('#Title').val(),
                AssignedTo :abp.session.userId,
                Status: 1
            }).done(function () {
                $("#Title").val("");
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.UpdateTodoTVC', { TaskId: Id, ModuleId: ModuleId});


            }).always(function () {
            });
        //    _createOrEditModal.open({ ParentId: this.id, MasterRecordId: this.id, ModuleId: 10 });
        });



        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskModal'
        });
        $('#OpenUserLookupTableButton').click(function () {

            var todolist = _$todolistInformationForm.serializeFormToObject();

            _TodolistuserLookupTableModal.open({ id: todolist.assignedTo, displayName: todolist.userName }, function (data) {
                _$todolistInformationForm.find('input[name=userName]').val(data.displayName);
                _$todolistInformationForm.find('input[name=assignedTo]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$todolistInformationForm.find('input[name=userName]').val('');
            _$todolistInformationForm.find('input[name=assignedTo]').val('');
        });
       abp.event.on('app.UpdateTodoTVC', function (data) {
           UpdateTodoTVC(data);
       });

       function UpdateTodoTVC(data) {
            debugger;
           abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/UpdateTodoVC',
                dataType: "html",
               // contentType: "application/json; charset=utf-8",
                data: { TaskId: data.TaskId, ModuleId: data.ModuleId },
                success: function (data) {
                    debugger;
                    $("#taskManagement").html("");
                    $("#taskManagement").html(data);
                    abp.ui.clearBusy();

                },
                error: function (data) {
                    abp.ui.clearBusy();

               },
            });

        }


        $(document).on("change", '#Progress', function (e) {
            e.stopImmediatePropagation();
            _todolistsService.updateProgress({
                id:$("#Id").val(),
                progress:this.value
            }).done(function () {
                abp.event.trigger('app.UpdateKanbanBoard');

            }).always(function () {
            });
        });
        //$(document).on("change", '#consent', function () {
        //    if (this.checked) {
        //        if (!_$todolistInformationForm.valid()) {
        //            return;
        //        }
        //        if ($('#Todolist_AssignedTo').prop('required') && $('#Todolist_AssignedTo').val() == '') {
        //            abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
        //            return;
        //        }

        //        var todolist = _$todolistInformationForm.serializeFormToObject();

        //        _modalManager.setBusy(true);
        //        _todolistsService.createOrEdit(
        //            todolist
        //        ).done(function () {
        //            abp.notify.info(app.localize('SavedSuccessfully'));
        //            _modalManager.close();
        //            debugger;
        //            abp.event.trigger('app.UpdateKanbanBoard');
        //            abp.event.trigger('app.createOrEditTodoModalSaved');
        //            abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val() });
        //            abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());


        //        }).always(function () {
        //            _modalManager.setBusy(false);
        //        });
        //    }
        //});

        $("#isCompleted").click(function () {
            if (this.checked) {
                $("#status").val('4');
            } else {
                $("#status").val($("#oldStatus").val());
            }
        });

        this.save = function () {
            debugger;

            if (!_$todolistInformationForm.valid()) {
                return;
            }
            debugger;
            var Mid = $('#MasterRecordId').val();
            var messageLength = CKEDITOR.instances['comment' + Mid].getData().trim().length;

            if (messageLength != 0) {
                abp.message.warn('Please post the comment before saving');
                return;
            }
            //if (($('#OldProgress').val() != undefined && $('#OldProgress').val() == $('#Progress').val())) {
            //    abp.message.warn("Progress is same.Do you want to update the progess");
            //    return;
            //}
            //if ($('#Todolist_AssignedTo').val() == '') {
            //    abp.message.info(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
            var User = [];

            var todolist = _$todolistInformationForm.serializeFormToObject();
            $("#assignedTo :selected").each(function () {

                User.push(this.value);
            });
            //todolist.assignedTo = $("#assignedTo").val()
            todolist.User = User;

            var ModuleId = $('#ModuleId').val();
            var Id = $('#Id').val();
            _modalManager.setBusy(true);
            _todolistsService.createOrEdit(
                todolist
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                debugger;
                $("#status").val("")
                abp.event.trigger('app.UpdateKanbanBoard');
                abp.event.trigger('app.createOrEditTodoModalSaved');
                if ($('#ModuleId').val()=="3")
                {
                abp.event.trigger('app.updateDatatable' + $('#keyresultId').val());
                 abp.event.trigger('app.UpdateTodoVC', { TaskId: $('#keyresultId').val(), ModuleId: ModuleId });

                }
                else
                {
                    abp.event.trigger('app.UpdateTodoTVC', { TaskId: $('#Id').val(), ModuleId: ModuleId });

                }
               
               
                abp.event.trigger('app.createOrEditTodolist' + $('#hazardId').val());


            }).always(function () {
                _modalManager.setBusy(false);
            });
        };


        debugger;
        const measure = $('select#measure')
        const ammount = $('input#num')
        const timer = $('#timer')
        const s = $(timer).find('.seconds')
        const m = $(timer).find('.minutes')
        const h = $(timer).find('.hours')

        var seconds = 0
        var minutes = 0
        var hours = 0

        var interval = null;

        var clockType = undefined;

        $('button#start-countdown').on('click', function () {
            if ($(ammount).val() != '' && $(ammount).val() > 0 && $(measure).val() != 0) {
                clockType = 'countdown'
                startClock()
            }
            else if ($(ammount).val() == '') {
                alert('Type in the Ammount')
            }
            else if ($(measure).val() == 0) {
                alert('Select the Unit')
            }
        })

        $('button#start-cronometer').on('click', function () {
            clockType = 'cronometer'
            if ($(ammount).val() != '' && $(measure).val() == 0) {
                alert('Select the Unit')
            } else if ($(ammount).val() > -1) {
                startClock()
            }
        })

        $('button#stop-timer').on('click', function () {
            pauseClock()
        })

        $('button#reset-timer').on('click', function () {
            restartClock()
        })

        $('button#resume-timer').on('click', function () {
            $('button#resume-timer').fadeOut(100)
            $('button#reset-timer').fadeOut(100)
            switch (clockType) {
                case 'countdown':
                    countdown()
                    break
                case 'cronometer':
                    cronometer()
                    break
                default:
                    break;
            }
        })

        function pad(d) {
            return (d < 10) ? '0' + d.toString() : d.toString()
        }

        function startClock() {
            hasStarted = false
            hasEnded = false

            seconds = 0
            minutes = 0
            hours = 0

            switch ($(measure).val()) {
                case 's':
                    if ($(ammount).val() > 3599) {
                        let hou = Math.floor($(ammount).val() / 3600)
                        hours = hou
                        let min = Math.floor(($(ammount).val() - (hou * 3600)) / 60)
                        minutes = min;
                        let sec = ($(ammount).val() - (hou * 3600)) - (min * 60)
                        seconds = sec
                    }
                    else if ($(ammount).val() > 59) {
                        let min = Math.floor($(ammount).val() / 60)
                        minutes = min
                        let sec = $(ammount).val() - (min * 60)
                        seconds = sec
                    }
                    else {
                        seconds = $(ammount).val()
                    }
                    break
                case 'm':
                    if ($(ammount).val() > 59) {
                        let hou = Math.floor($(ammount).val() / 60)
                        hours = hou
                        let min = $(ammount).val() - (hou * 60)
                        minutes = min
                    }
                    else {
                        minutes = $(ammount).val()
                    }
                    break
                case 'h':
                    hours = $(ammount).val()
                    break
                default:
                    break
            }

            if (seconds <= 10 && clockType == 'countdown' && minutes == 0 && hours == 0) {
                $(timer).find('span').addClass('red')
            }

            refreshClock()

            $('.input-wrapper').slideUp(350)
            setTimeout(function () {
                $('#timer').fadeIn(350)
                $('#stop-timer').fadeIn(350)

            }, 350)

            switch (clockType) {
                case 'countdown':
                    countdown()
                    break
                case 'cronometer':
                    cronometer()
                    break
                default:
                    break;
            }
        }

        function restartClock() {
            clear(interval)
            hasStarted = false
            hasEnded = false

            seconds = 0
            minutes = 0
            hours = 0

            $(s).text('00')
            $(m).text('00')
            $(h).text('00')

            $(timer).find('span').removeClass('red')

            $('#timer').fadeOut(350)
            $('#stop-timer').fadeOut(100)
            $('button#resume-timer').fadeOut(100)
            $('button#reset-timer').fadeOut(100)
            setTimeout(function () {
                $('.input-wrapper').slideDown(350)
            }, 350)
        }

        function pauseClock() {
            clear(interval)
            $('#resume-timer').fadeIn()
            $('#reset-timer').fadeIn()
        }

        var hasStarted = false
        var hasEnded = false
        if (hours == 0 && minutes == 0 && seconds == 0 && hasStarted == true) {
            hasEnded = true
        }

        function countdown() {
            hasStarted = true
            interval = setInterval(() => {
                if (hasEnded == false) {
                    if (seconds <= 11 && minutes == 0 && hours == 0) {
                        $(timer).find('span').addClass('red')
                    }

                    if (seconds == 0 && minutes == 0 || (hours > 0 && minutes == 0 && seconds == 0)) {
                        hours--
                        minutes = 59
                        seconds = 60
                        refreshClock()
                    }

                    if (seconds > 0) {
                        seconds--
                        refreshClock()
                    }
                    else if (seconds == 0) {
                        minutes--
                        seconds = 59
                        refreshClock()
                    }
                }
                else {
                    restartClock()
                }

            }, 1000)
        }

        function cronometer() {
            hasStarted = true
            interval = setInterval(() => {
                if (seconds < 59) {
                    seconds++
                    refreshClock()
                }
                else if (seconds == 59) {
                    minutes++
                    seconds = 0
                    refreshClock()
                }

                if (minutes == 60) {
                    hours++
                    minutes = 0
                    seconds = 0
                    refreshClock()
                }

            }, 1000)
        }

        function refreshClock() {
            $(s).text(pad(seconds))
            $(m).text(pad(minutes))
            if (hours < 0) {
                $(s).text('00')
                $(m).text('00')
                $(h).text('00')
            } else {
                $(h).text(pad(hours))
            }

            if (hours == 0 && minutes == 0 && seconds == 0 && hasStarted == true) {
                hasEnded = true
                alert('The Timer has Ended !')
            }
        }

        function clear(intervalID) {
            clearInterval(intervalID)
            console.log('cleared the interval called ' + intervalID)
        }
    };
   

})(jQuery);



