(function () {
    $(function () {
        var _businessImpactsService = abp.services.app.businessImpacts;

        var _$businessImpactInformationForm = $('form[name=BusinessImpactInformationsForm]');
        _$businessImpactInformationForm.validate();

        var _createOrEditHModal = new app.XL1ModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIProcessModal'
        });

        var _createOrEditRModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIDepartments/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBIDepartmentModal'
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
        $(".select2-employee").select2();

        $(document).on("click", ".addhazard", function () {
            debugger
            var id = this.id;
            var activity = $(this).data("title");
            var ImpactId = $(this).data("impactid");

            _createOrEditHModal.open({ id: id, Activityname: activity, ImpactId: ImpactId });

        });

        $(document).on("click", ".addrisk", function () {
            var id = this.id;
            var activity = $(this).data("title");
            var ImpactId = $(this).data("impactid");
            _createOrEditRModal.open({ id: id, Activityname: activity, ImpactId: ImpactId });

        });


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        abp.event.on('app.UpdateActivity', function (input) {

            abp.ui.setBusy();
            //   e.preventDefault()

            $.get(abp.appPath + "App/BusinessImpacts/UpdateDepartmentsVC",
                { Departments: input.departments, businessImpactId: input.id },
                function (data) {
                    $(".RiskActivity").html(" ");
                    debugger
                    $(".RiskActivity").html(data);
                    //$('#kt_repeater_1').repeater({
                    //    initEmpty: false,

                    //    defaultValues: {
                    //        'text-input': 'foo'
                    //    },

                    //    show: function () {
                    //        debugger;
                    //        $(this).find("div[id='ion'").hide();

                    //        var repeaterItems = $('span[id="increment"]').length;
                    //        $(this).find("span[id='increment'").text(repeaterItems);
                    //        //var el = $(this).prev().find(".R").children().children("input").attr("id");
                    //        //el = parseInt(el.slice(-1));

                    //        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                    //        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                    //        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                    //        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                    //        //}
                    //        debugger;
                    //        if ($(this).find("a").length != 0) {
                    //            var id = $(this).find("a")[0].id;
                    //            $(this).find("a[id='" + id + "'").attr('id', "");
                    //            $(this).find("div[class='input-group-append'").attr('id', "");

                    //            $(this).find("div")[6].innerHTML = "";

                    //        }
                    //        $(this).slideDown();
                    //    },

                    //    hide: function (deleteElement) {
                    //        var params = [this];
                    //        debugger
                    //        var id = "";
                    //        if ($(this).find("a").length != 0) {
                    //            id = $(this).find("a")[0].id;
                    //        }
                    //        if (id != "") {
                    //            abp.message.confirm(
                    //                '',
                    //                app.localize('AreYouSure'),
                    //                function (isConfirmed) {
                    //                    if (isConfirmed) {
                    //                        _riskActivitiesService.delete({
                    //                            id: id
                    //                        }).done(function () {
                    //                            $(this).slideUp(deleteElement);
                    //                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                    //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                    //                            for (let i = 0; i < repeaterItems; i++) {
                    //                                if ((parseInt(this.innerText) - 1) == i) {
                    //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                                }
                    //                                else if ((parseInt(this.innerText) - 1) < i) {
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                                }
                    //                                else {
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                    //                                }
                    //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                            }

                    //                        });
                    //                    }
                    //                }
                    //            );
                    //        }
                    //        else {
                    //            $(this).slideUp(deleteElement);
                    //            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                    //            for (let i = 0; i < repeaterItems; i++) {
                    //                if ((parseInt(this.innerText) - 1) == i) {
                    //                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                }
                    //                else if ((parseInt(this.innerText) - 1) < i) {
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                    //                }
                    //                else {
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                    //                }
                    //                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                    //            }

                    //        }

                    //    }
                    //});

                }).always(function () {
                    abp.ui.clearBusy();
                });

        });


        //$('#kt_repeater_1').repeater({
        //    initEmpty: false,

        //    defaultValues: {
        //        'text-input': 'foo'
        //    },

        //    show: function () {
        //        debugger;
        //        $(this).find("div[id='ion'").hide();

        //        var repeaterItems = $('span[id="increment"]').length;
        //        $(this).find("span[id='increment'").text(repeaterItems);
        //        //var el = $(this).prev().find(".R").children().children("input").attr("id");
        //        //el = parseInt(el.slice(-1));

        //        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
        //        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
        //        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
        //        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

        //        //}
        //        debugger;
        //        if ($(this).find("a").length != 0) {
        //            var id = $(this).find("a")[0].id;
        //            $(this).find("a[id='" + id + "'").attr('id', "");
        //            $(this).find("div[class='input-group-append'").attr('id', "");

        //            $(this).find("div")[6].innerHTML = "";

        //        }
        //        $(this).slideDown();
        //    },

        //    hide: function (deleteElement) {
        //        var params = [this];
        //        debugger
        //        var id = "";
        //        if ($(this).find("a").length != 0) {
        //            id = $(this).find("a")[0].id;
        //        }
        //        if (id != "") {
        //            abp.message.confirm(
        //                '',
        //                app.localize('AreYouSure'),
        //                function (isConfirmed) {
        //                    if (isConfirmed) {
        //                        _riskActivitiesService.delete({
        //                            id: id
        //                        }).done(function () {
        //                            $(this).slideUp(deleteElement);
        //                            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //                            for (let i = 0; i < repeaterItems; i++) {
        //                                if ((parseInt(this.innerText) - 1) == i) {
        //                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else if ((parseInt(this.innerText) - 1) < i) {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                                }
        //                                else {
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                                }
        //                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                            }

        //                        });
        //                    }
        //                }
        //            );
        //        }
        //        else {
        //            $(this).slideUp(deleteElement);
        //            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

        //            for (let i = 0; i < repeaterItems; i++) {
        //                if ((parseInt(this.innerText) - 1) == i) {
        //                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                }
        //                else if ((parseInt(this.innerText) - 1) < i) {
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

        //                }
        //                else {
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

        //                }
        //                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
        //            }

        //        }

        //    }
        //});


        $('#organizationUnits').on('change', function () {
            debugger;
            var selectedOptions = $(this).find(':selected').map(function () {
                return $(this).val();
            }).get().join(', ');
            console.log('Selected options:', selectedOptions);
            abp.event.trigger('app.UpdateActivity', { departments: selectedOptions, businessImpactId: $("#id").val() })
        });
        function save(successCallback) {
            if (!_$businessImpactInformationForm.valid()) {
                return;
            }

            // Serialize dynamic panels before saving
            serializeDynamicPanels();

            debugger;
            var businessImpact = _$businessImpactInformationForm.serializeFormToObject();
            Departments = [];
            //var OrganizationUnits = [];
            //$("#OrganizationUnits :selected").each(function () {

            //    OrganizationUnits.push(this.value);
            //});
            //for (i in businessImpact.Repeated) {
            //    var json = {};
            //    json["Id"] = businessImpact.Repeated[i].BusinessImpactId || '0';
            //    json["Department"] = businessImpact.Repeated[i].Department || '0';

            //    Departments.push(json);
            //}
            var selectedOptions = $("#organizationUnits").find(':selected').map(function () {
                return $(this).val();
            }).get().join(', ');
            var selectedOptions1 = $("#teams").find(':selected').map(function () {
                return $(this).val();
            }).get().join(', ');
            // businessImpact.Departments = Departments,
            businessImpact.OrganizationUnits = selectedOptions;
            businessImpact.Teams = selectedOptions1;


            abp.ui.setBusy();
            _businessImpactsService.createOrEdit(
                businessImpact
            ).done(function (data) {
                $("#id").val(data);

                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditBusinessImpactModalSaved');
                abp.event.trigger('app.UpdateActivity', { departments: selectedOptions, id: data });

                //if(typeof(successCallback)==='function'){
                //     successCallback();
                //}
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$businessImpactInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/BusinessImpacts";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        // Dynamic Panel Generator functionality
        let panelCounter = 0;
        let currentEditingInput = null;

        // Elements
        const panelsContainer = $('#panels-container');
        const addPanelBtn = $('#add-panel-btn');
        const addFirstPanelBtn = $('#add-first-panel');
        const optionsModal = $('#options-modal');
        const optionsContainer = $('#options-container');
        const addOptionBtn = $('#add-option-btn');
        const saveOptionsBtn = $('#save-options');

        // Event listeners
        addPanelBtn.on('click', addPanel);
        addFirstPanelBtn.on('click', addPanel);

        $('.input-option').on('click', function () {
            const type = $(this).data('type');
            addInputToActivePanel(type);
        });

        addOptionBtn.on('click', addOptionField);
        saveOptionsBtn.on('click', saveOptions);

        function addPanel() {
            panelCounter++;
            const panelId = `dynamic-panel-${panelCounter}`;

            // Remove empty state if it exists
            $('.empty-state').hide();

            const panelHtml = `
                <div class="card mb-3 dynamic-panel" id="${panelId}" data-panel-id="${panelCounter}">
                    <div class="card-header panel-header">
                        <h6 class="mb-0 d-flex justify-content-between align-items-center">
                            <span class="panel-title" ondblclick="editPanelTitle(this)">Panel ${panelCounter}</span>
                            <div class="panel-controls">
                                <button type="button" class="btn btn-sm toggle-panel" title="Collapse/Expand">
                                    <i class="fas fa-minus"></i>
                                </button>
                                <button type="button" class="btn btn-sm delete-panel" title="Delete Panel">
                                    <i class="fas fa-trash"></i>
                                </button>
                            </div>
                        </h6>
                    </div>
                    <div class="card-body panel-body">
                        <div class="row">
                            <div class="col-12">
                                <p class="text-muted">Click on input types above to add elements to this panel.</p>
                            </div>
                        </div>
                    </div>
                </div>
            `;

            panelsContainer.append(panelHtml);
            setActivePanel(panelId);

            // Add event listeners for the new panel
            $(`#${panelId} .toggle-panel`).on('click', function () {
                const icon = $(this).find('i');
                const panelBody = $(this).closest('.card').find('.card-body');

                if (icon.hasClass('fa-minus')) {
                    icon.removeClass('fa-minus').addClass('fa-plus');
                    panelBody.hide();
                } else {
                    icon.removeClass('fa-plus').addClass('fa-minus');
                    panelBody.show();
                }
            });

            $(`#${panelId} .delete-panel`).on('click', function () {
                if (confirm('Are you sure you want to delete this panel?')) {
                    $(this).closest('.card').remove();
                    if ($('.dynamic-panel').length === 0) {
                        showEmptyState();
                    }
                }
            });
        }

        function setActivePanel(panelId) {
            $('.dynamic-panel').removeClass('active-panel').find('.card-header');//.removeClass('bg-primary text-white');
            $(`#${panelId}`).addClass('active-panel').find('.card-header');//.addClass('bg-primary text-white');
        }

        function addInputToActivePanel(type) {
            const activePanel = $('.active-panel');
            if (activePanel.length === 0) {
                abp.notify.warn('Please select a panel first by clicking on it');
                return;
            }

            const panelBody = activePanel.find('.card-body');
            const inputId = `input-${Date.now()}`;

            let inputHtml = '';

            switch (type) {
                case 'text':
                    inputHtml = createTextInput(inputId, 'Text Input');
                    break;
                case 'number':
                    inputHtml = createNumberInput(inputId, 'Number Input');
                    break;
                case 'email':
                    inputHtml = createEmailInput(inputId, 'Email Input');
                    break;
                case 'password':
                    inputHtml = createPasswordInput(inputId, 'Password Input');
                    break;
                case 'date':
                    inputHtml = createDateInput(inputId, 'Date Input');
                    break;
                case 'textarea':
                    inputHtml = createTextareaInput(inputId, 'Text Area');
                    break;
                case 'range':
                    inputHtml = createRangeInput(inputId, 'Range Slider');
                    break;
                case 'color':
                    inputHtml = createColorInput(inputId, 'Color Picker');
                    break;
                case 'file':
                    inputHtml = createFileInput(inputId, 'File Upload');
                    break;
                case 'checkbox':
                    inputHtml = createCheckboxInput(inputId, 'Checkbox Options');
                    break;
                case 'radio':
                    inputHtml = createRadioInput(inputId, 'Radio Options');
                    break;
            }

            // Remove the placeholder text if it exists
            panelBody.find('p.text-muted').remove();
            panelBody.append(inputHtml);

            // Add event listeners for the new input
            addInputEventListeners(inputId, type);
        }

        function createTextInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="text">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label " title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="text" class="form-control" id="${inputId}" placeholder="Enter text">
                </div>
            `;
        }

        function createNumberInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="number">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="number" class="form-control" id="${inputId}" placeholder="Enter number">
                </div>
            `;
        }

        function createEmailInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="email">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="email" class="form-control" id="${inputId}" placeholder="Enter email">
                </div>
            `;
        }

        function createPasswordInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="password">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="password" class="form-control" id="${inputId}" placeholder="Enter password">
                </div>
            `;
        }

        function createDateInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="date">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="date" class="form-control" id="${inputId}">
                </div>
            `;
        }

        function createTextareaInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="textarea">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <textarea class="form-control" id="${inputId}" rows="3" placeholder="Enter text"></textarea>
                </div>
            `;
        }

        function createRangeInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="range">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="range" class="form-control-range" id="${inputId}" min="0" max="100" value="50">
                    <small class="form-text text-muted">Value: <span id="${inputId}-value">50</span></small>
                </div>
            `;
        }

        function createColorInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="color">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="color" class="form-control form-control-color" id="${inputId}" value="#007bff">
                </div>
            `;
        }

        function createFileInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="file">
                    <label for="${inputId}" class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <input type="file" class="form-control-file" id="${inputId}">
                </div>
            `;
        }

        function createCheckboxInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="checkbox">
                    <label class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                            <i class="fas fa-cog"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <div class="checkbox-options">
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" id="${inputId}-1" value="option1">
                            <label class="form-check-label" for="${inputId}-1">Option 1</label>
                        </div>
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" id="${inputId}-2" value="option2">
                            <label class="form-check-label" for="${inputId}-2">Option 2</label>
                        </div>
                    </div>
                </div>
            `;
        }

        function createRadioInput(inputId, label) {
            return `
                <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="radio">
                    <label class="form-label">${label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                            <i class="fas fa-cog"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <div class="radio-options">
                        <div class="form-check">
                            <input class="form-check-input" type="radio" name="${inputId}" id="${inputId}-1" value="option1">
                            <label class="form-check-label" for="${inputId}-1">Option 1</label>
                        </div>
                        <div class="form-check">
                            <input class="form-check-input" type="radio" name="${inputId}" id="${inputId}-2" value="option2">
                            <label class="form-check-label" for="${inputId}-2">Option 2</label>
                        </div>
                    </div>
                </div>
            `;
        }

        function addInputEventListeners(inputId, type) {
            const inputGroup = $(`.input-group-custom[data-input-id="${inputId}"]`);

            // Remove input button
            inputGroup.find('.remove-input').on('click', function () {
                if (confirm('Are you sure you want to remove this input?')) {
                    inputGroup.remove();
                }
            });

            // Edit label button
            inputGroup.find('.edit-label').on('click', function () {
                const label = inputGroup.find('.form-label');
                const currentText = label.text();
                const newText = prompt('Enter new label:', currentText);
                if (newText && newText.trim() !== '') {
                    label.text(newText.trim());
                }
            });

            // Configure options button (for checkbox and radio)
            inputGroup.find('.configure-options').on('click', function () {
                currentEditingInput = inputGroup;
                showOptionsModal(type);
            });

            // Range input value display
            if (type === 'range') {
                inputGroup.find('input[type="range"]').on('input', function () {
                    inputGroup.find(`#${inputId}-value`).text($(this).val());
                });
            }
        }

        function showOptionsModal(type) {
            optionsContainer.empty();

            const currentOptions = currentEditingInput.find('.form-check');
            currentOptions.each(function () {
                const label = $(this).find('.form-check-label').text();
                const value = $(this).find('.form-check-input').val();
                addOptionField(label, value);
            });

            if (currentOptions.length === 0) {
                addOptionField('Option 1', 'option1');
                addOptionField('Option 2', 'option2');
            }

            optionsModal.modal('show');
        }

        function addOptionField(text = '', value = '') {
            const optionHtml = `
                <div class="form-row align-items-center mb-2 option-item">
                    <div class="col-5">
                        <input type="text" class="form-control option-text" placeholder="Option text" value="${text}">
                    </div>
                    <div class="col-5">
                        <input type="text" class="form-control option-value" placeholder="Option value" value="${value}">
                    </div>
                    <div class="col-2">
                        <button type="button" class="btn btn-sm  remove-option">
                            <i class="fas fa-times"></i>
                        </button>
                    </div>
                </div>
            `;

            optionsContainer.append(optionHtml);

            // Add remove option event listener
            optionsContainer.find('.remove-option').last().on('click', function () {
                $(this).closest('.option-item').remove();
            });
        }

        function saveOptions() {
            if (!currentEditingInput) return;

            const type = currentEditingInput.data('type');
            const inputId = currentEditingInput.data('input-id');
            const optionsDiv = currentEditingInput.find(type === 'checkbox' ? '.checkbox-options' : '.radio-options');

            optionsDiv.empty();

            let optionCounter = 1;
            optionsContainer.find('.option-item').each(function () {
                const text = $(this).find('.option-text').val().trim();
                const value = $(this).find('.option-value').val().trim();

                if (text && value) {
                    const optionId = `${inputId}-${optionCounter}`;
                    const inputType = type === 'checkbox' ? 'checkbox' : 'radio';
                    const nameAttr = type === 'radio' ? `name="${inputId}"` : '';

                    const optionHtml = `
                        <div class="form-check">
                            <input class="form-check-input" type="${inputType}" ${nameAttr} id="${optionId}" value="${value}">
                            <label class="form-check-label" for="${optionId}">${text}</label>
                        </div>
                    `;

                    optionsDiv.append(optionHtml);
                    optionCounter++;
                }
            });

            optionsModal.modal('hide');
            currentEditingInput = null;
        }

        function showEmptyState() {
            panelsContainer.html(`
                <div class="empty-state text-center py-4">
                    <i class="fas fa-inbox text-muted" style="font-size: 48px;"></i>
                    <p class="text-muted mt-3 mb-3">No panels created yet. Add your first panel to get started.</p>
                    <button type="button" id="add-first-panel" class="btn btn-primary btn-sm">
                        <i class="fas fa-plus mr-2"></i>Create First Panel
                    </button>
                </div>
            `);

            $('#add-first-panel').on('click', addPanel);
        }

        // Click event to set active panel
        $(document).on('click', '.dynamic-panel', function () {
            setActivePanel($(this).attr('id'));
        });

        // Global function for editing panel titles
        window.editPanelTitle = function (element) {
            const currentTitle = $(element).text();
            const newTitle = prompt('Enter new panel title:', currentTitle);
            if (newTitle && newTitle.trim() !== '') {
                $(element).text(newTitle.trim());
            }
        };

        // Serialize dynamic panels to JSON
        function serializeDynamicPanels() {
            const panels = [];

            $('.dynamic-panel').each(function () {
                const panel = $(this);
                const panelData = {
                    id: panel.attr('id'),
                    title: panel.find('.panel-title').text(),
                    collapsed: panel.find('.card-body').is(':hidden'),
                    inputs: []
                };

                // Serialize each input in the panel
                panel.find('.input-group-custom').each(function () {
                    const inputGroup = $(this);
                    const inputData = {
                        id: inputGroup.data('input-id'),
                        type: inputGroup.data('type'),
                        label: inputGroup.find('.form-label').text()
                    };

                    // Get input value based on type
                    const inputElement = inputGroup.find('input, textarea, select').first();
                    if (inputElement.length) {
                        if (inputData.type === 'checkbox') {
                            inputData.options = [];
                            inputGroup.find('.checkbox-options .form-check').each(function () {
                                const checkbox = $(this).find('input[type="checkbox"]');
                                const label = $(this).find('.form-check-label').text();
                                inputData.options.push({
                                    text: label,
                                    value: checkbox.val(),
                                    checked: checkbox.is(':checked')
                                });
                            });
                        } else if (inputData.type === 'radio') {
                            inputData.options = [];
                            inputData.selectedValue = null;
                            inputGroup.find('.radio-options .form-check').each(function () {
                                const radio = $(this).find('input[type="radio"]');
                                const label = $(this).find('.form-check-label').text();
                                inputData.options.push({
                                    text: label,
                                    value: radio.val()
                                });
                                if (radio.is(':checked')) {
                                    inputData.selectedValue = radio.val();
                                }
                            });
                        } else {
                            inputData.value = inputElement.val();
                        }
                    }

                    panelData.inputs.push(inputData);
                });

                panels.push(panelData);
            });

            const dynamicJson = JSON.stringify({ panels: panels });
            $('#dynamicJson').val(dynamicJson);
            console.log('Serialized Dynamic Panels:', dynamicJson);
        }

        // Load dynamic panels from JSON
        function loadDynamicPanels() {
            const dynamicJsonValue = $('#dynamicJson').val();

            if (!dynamicJsonValue || dynamicJsonValue.trim() === '') {
                return;
            }

            try {
                const data = JSON.parse(dynamicJsonValue);

                if (data.panels && data.panels.length > 0) {
                    // Remove empty state
                    $('.empty-state').hide();

                    // Clear existing panels
                    $('.dynamic-panel').remove();

                    // Recreate panels from JSON
                    data.panels.forEach(function (panelData) {
                        recreatePanel(panelData);
                    });

                    console.log('Loaded Dynamic Panels:', data.panels.length + ' panels restored');
                }
            } catch (error) {
                console.error('Error loading dynamic panels:', error);
                abp.notify.error('Error loading saved dynamic panels');
            }
        }

        // Recreate a panel from saved data
        function recreatePanel(panelData) {
            const panelHtml = `
                <div class="card mb-3 dynamic-panel" id="${panelData.id}" data-panel-id="${panelData.id.replace('dynamic-panel-', '')}">
                    <div class="card-header panel-header">
                        <h6 class="mb-0 d-flex justify-content-between align-items-center">
                            <span class="panel-title" ondblclick="editPanelTitle(this)">${panelData.title}</span>
                            <div class="panel-controls">
                                <button type="button" class="btn btn-sm toggle-panel" title="Collapse/Expand">
                                    <i class="fas fa-${panelData.collapsed ? 'plus' : 'minus'}"></i>
                                </button>
                                <button type="button" class="btn btn-sm delete-panel" title="Delete Panel">
                                    <i class="fas fa-trash"></i>
                                </button>
                            </div>
                        </h6>
                    </div>
                    <div class="card-body panel-body" style="${panelData.collapsed ? 'display: none;' : ''}">
                        <div class="row">
                            <div class="col-12">
                                <!-- Inputs will be added here -->
                            </div>
                        </div>
                    </div>
                </div>
            `;

            panelsContainer.append(panelHtml);

            const panel = $(`#${panelData.id}`);

            // Add event listeners for the recreated panel
            panel.find('.toggle-panel').on('click', function () {
                const icon = $(this).find('i');
                const panelBody = $(this).closest('.card').find('.card-body');

                if (icon.hasClass('fa-minus')) {
                    icon.removeClass('fa-minus').addClass('fa-plus');
                    panelBody.hide();
                } else {
                    icon.removeClass('fa-plus').addClass('fa-minus');
                    panelBody.show();
                }
            });

            panel.find('.delete-panel').on('click', function () {
                if (confirm('Are you sure you want to delete this panel?')) {
                    $(this).closest('.card').remove();
                    if ($('.dynamic-panel').length === 0) {
                        showEmptyState();
                    }
                }
            });

            // Recreate inputs
            if (panelData.inputs && panelData.inputs.length > 0) {
                const panelBody = panel.find('.card-body');
                panelBody.find('p.text-muted').remove(); // Remove placeholder text

                panelData.inputs.forEach(function (inputData) {
                    recreateInput(panelBody, inputData);
                });
            }

            // Update panel counter to avoid ID conflicts
            const panelNumber = parseInt(panelData.id.replace('dynamic-panel-', ''));
            if (panelNumber >= panelCounter) {
                panelCounter = panelNumber + 1;
            }
        }

        // Recreate an input from saved data
        function recreateInput(panelBody, inputData) {
            let inputHtml = '';

            switch (inputData.type) {
                case 'text':
                    inputHtml = createTextInput(inputData.id, inputData.label);
                    break;
                case 'number':
                    inputHtml = createNumberInput(inputData.id, inputData.label);
                    break;
                case 'email':
                    inputHtml = createEmailInput(inputData.id, inputData.label);
                    break;
                case 'password':
                    inputHtml = createPasswordInput(inputData.id, inputData.label);
                    break;
                case 'date':
                    inputHtml = createDateInput(inputData.id, inputData.label);
                    break;
                case 'textarea':
                    inputHtml = createTextareaInput(inputData.id, inputData.label);
                    break;
                case 'range':
                    inputHtml = createRangeInput(inputData.id, inputData.label);
                    break;
                case 'color':
                    inputHtml = createColorInput(inputData.id, inputData.label);
                    break;
                case 'file':
                    inputHtml = createFileInput(inputData.id, inputData.label);
                    break;
                case 'checkbox':
                    inputHtml = createCheckboxInputFromData(inputData);
                    break;
                case 'radio':
                    inputHtml = createRadioInputFromData(inputData);
                    break;
            }

            panelBody.append(inputHtml);

            // Set the value for simple inputs
            if (inputData.value !== undefined && ['text', 'number', 'email', 'password', 'date', 'textarea', 'range', 'color'].includes(inputData.type)) {
                const inputElement = panelBody.find(`#${inputData.id}`);
                inputElement.val(inputData.value);

                // Update range display if needed
                if (inputData.type === 'range') {
                    panelBody.find(`#${inputData.id}-value`).text(inputData.value);
                }
            }

            // Add event listeners for the recreated input
            addInputEventListeners(inputData.id, inputData.type);
        }

        // Create checkbox input from saved data
        function createCheckboxInputFromData(inputData) {
            let optionsHtml = '';
            if (inputData.options) {
                inputData.options.forEach(function (option, index) {
                    const optionId = `${inputData.id}-${index + 1}`;
                    const checkedAttr = option.checked ? 'checked' : '';
                    optionsHtml += `
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" id="${optionId}" value="${option.value}" ${checkedAttr}>
                            <label class="form-check-label" for="${optionId}">${option.text}</label>
                        </div>
                    `;
                });
            }

            return `
                <div class="form-group input-group-custom" data-input-id="${inputData.id}" data-type="checkbox">
                    <label class="form-label">${inputData.label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                            <i class="fas fa-cog"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <div class="checkbox-options">
                        ${optionsHtml}
                    </div>
                </div>
            `;
        }

        // Create radio input from saved data
        function createRadioInputFromData(inputData) {
            let optionsHtml = '';
            if (inputData.options) {
                inputData.options.forEach(function (option, index) {
                    const optionId = `${inputData.id}-${index + 1}`;
                    const checkedAttr = option.value === inputData.selectedValue ? 'checked' : '';
                    optionsHtml += `
                        <div class="form-check">
                            <input class="form-check-input" type="radio" name="${inputData.id}" id="${optionId}" value="${option.value}" ${checkedAttr}>
                            <label class="form-check-label" for="${optionId}">${option.text}</label>
                        </div>
                    `;
                });
            }

            return `
                <div class="form-group input-group-custom" data-input-id="${inputData.id}" data-type="radio">
                    <label class="form-label">${inputData.label}</label>
                    <div class="input-actions mb-2">
                        <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                            <i class="fas fa-cog"></i>
                        </button>
                        <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    <div class="radio-options">
                        ${optionsHtml}
                    </div>
                </div>
            `;
        }

        // Team Cards functionality
        $('#teams').on('change', function () {
            var selectedTeamIds = $(this).val() || [];
            if (selectedTeamIds.length > 0) {
                loadTeamCards(selectedTeamIds);
            } else {
                $('#teams-cards-container').empty();
            }
        });

        function loadTeamCards(teamIds) {
            $.ajax({
                url: '/App/BusinessImpacts/GetTeamDetails',
                type: 'POST',
                data: { teamIds: teamIds },
                success: function (response) {
                    if (response.success) {
                        renderTeamCards(response.result.data);
                    } else {
                        console.error('Error loading team details:', response.message);
                    }
                },
                error: function (xhr, status, error) {
                    console.error('Error loading team details:', error);
                }
            });
        }

        function renderTeamCards(teams) {
            var container = $('#teams-cards-container');
            container.empty();

            teams.forEach(function (team) {
                var teamCardHtml = createTeamCardHtml(team);
                container.append(teamCardHtml);
            });
        }

        function createTeamCardHtml(team) {
            var leadSection = '';
            if (team.teamLeader) {
                var leaderProfilePicture = `/Profile/GetProfilePictureByUser?userId=${team.teamLeader.userId}&profilePictureId=${team.teamLeader.profilePictureId || ''}`;
                leadSection = `
                    <div class="team-lead">
                        <img alt="Team lead" src="${leaderProfilePicture}" onerror="this.src='/Common/Images/default-profile-picture.png'" />
                        <div class="team-lead-text">
                            <span class="">Team Lead</span>
                            <span class="name">${team.teamLeader.fullName}</span>
                        </div>
                    </div>
                `;
            }

            var avatarsHtml = '';
            var memberCount = 0;

            if (team.teamMembers && team.teamMembers.length > 0) {
                memberCount = team.teamMembers.length;
                var visibleMembers = team.teamMembers.slice(0, 3);

                // Generate avatars for first 3 members
                visibleMembers.forEach(function(member) {
                    var memberProfilePicture = `/Profile/GetProfilePictureByUser?userId=${member.userId}&profilePictureId=${member.profilePictureId || ''}`;
                    avatarsHtml += `<img alt="${member.fullName}" src="${memberProfilePicture}" onerror="this.src='/Common/Images/default-profile-picture.png'" />`;
                });

                // Always show dropdown if there are members, showing ALL members with details
                if (memberCount > 0) {
                    var allMembersHtml = '';
                    team.teamMembers.forEach(function(member) {
                        var memberProfilePicture = `/Profile/GetProfilePictureByUser?userId=${member.userId}&profilePictureId=${member.profilePictureId || ''}`;
                        var email = member.email || 'No email';
                        var phone = member.phoneNumber || 'No phone';

                        allMembersHtml += `
                            <div class="enhanced-member-item">
                                <img src="${memberProfilePicture}" alt="${member.fullName}" onerror="this.src='/Common/Images/default-profile-picture.png'" />
                                <div class="member-details">
                                    <span class="member-name">${member.fullName}</span>
                                    <span class="member-email">${email}</span>
                                    <span class="member-phone">${phone}</span>
                                </div>
                            </div>
                        `;
                    });

                    var moreText = memberCount > 3 ? `+${memberCount - 3}` : 'View All';
                    avatarsHtml += `
                        <div class="team-more-container">
                            <span class="team-more" onclick="toggleRemainingMembers(this)">${moreText}</span>
                            <div class="remaining-members-dropdown" style="display: none;">
                                <div class="remaining-members-header">All Team Members (${memberCount})</div>
                                <div class="remaining-members-list">
                                    ${allMembersHtml}
                                </div>
                            </div>
                        </div>
                    `;
                }
            }

            return `
                <article class="team-card">
                    <div class="team-card-body">
                        <div class="team-name">
                            <span class="team-badge"></span>
                            <h4 class="team-title">${team.teamName}</h4>
                        </div>

                        ${leadSection}

                        <div class="team-meta">
                            <div class="team-avatars">
                                ${avatarsHtml}
                            </div>
                            <span class="team-count">${memberCount} member${memberCount !== 1 ? 's' : ''}</span>
                        </div>
                    </div>
                </article>
            `;
        }

        // Global function for toggle remaining members dropdown (matches BCP exactly)
        window.toggleRemainingMembers = function (element) {
            var teamCard = $(element).closest('.team-card');
            var dropdown = teamCard.find('.remaining-members-dropdown');

            // Hide all other dropdowns and remove elevation from other cards
            $('.remaining-members-dropdown').not(dropdown).hide();
            $('.team-card').not(teamCard).removeClass('team-card-elevated');

            if (dropdown.is(':visible')) {
                dropdown.hide();
                teamCard.removeClass('team-card-elevated');
            } else {
                dropdown.show();
                teamCard.addClass('team-card-elevated');

                // Close dropdown when clicking outside
                $(document).on('click.teamMembers', function (e) {
                    if (!$(e.target).closest('.team-card').length) {
                        dropdown.hide();
                        teamCard.removeClass('team-card-elevated');
                        $(document).off('click.teamMembers');
                    }
                });
            }
        };

        // Load existing team cards in edit mode
        function loadExistingTeamCards() {
            var selectedTeams = $('#teams').val();
            if (selectedTeams && selectedTeams.length > 0) {
                loadTeamCards(selectedTeams);
            }
        }

        // Load dynamic panels on page load if in edit mode
        $(document).ready(function () {
            setTimeout(function () {
                loadDynamicPanels();
                loadExistingTeamCards(); // Load team cards in edit mode
            }, 500); // Small delay to ensure DOM is fully ready
        });


    });
})();