(function ($) {
    app.modals.CreateOrEditBCMatrixModal = function () {

        var _bcMatrixesService = abp.services.app.bCMatrixes;

        var _modalManager;
        var _$bcMatrixInformationForm = null;

		
        debugger;
        let matrixData = [];
        if ($("#JsonData").val() != undefined) {
             matrixData = JSON.parse($("#JsonData").val());

        }

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcMatrixInformationForm = _modalManager.getModal().find('form[name=BCMatrixInformationsForm]');
            _$bcMatrixInformationForm.validate();


            const colors = {
                "#008000": "Insignificant",
                "#90EE90": "Low",
                "#FFFF00": "Moderate",
                "#FFA500": "High",
                "#FF0000": "Major"
            };

            const renderTable = () => {
                const table = $('#matrix');
                table.addClass('table m-0 table-sm table-striped table-light table-bordered table-hover');
                const tbody = table.find('tbody');
                tbody.empty();
                matrixData.forEach((levelData, levelIndex) => {
                    levelData.consequences.forEach((consequence, consequenceIndex) => {
                        const isFirstConsequence = consequenceIndex === 0;
                        tbody.append(`  
                    <tr data-level-index="${levelIndex}" data-consequence-index="${consequenceIndex}">  
                        ${isFirstConsequence ? `<td rowspan="${levelData.consequences.length}" class="score-cell" style="background-color: ${levelData.color};">${levelData.score}</td>` : ''}  
                        ${isFirstConsequence ? `  
                        <td rowspan="${levelData.consequences.length}" class="level-cell" style="background-color: ${levelData.color};">  
                            <div contenteditable="true" class="level-text" data-level-index="${levelIndex}" style="border: none;">${levelData.level}</div>  
                            <input type="text" class="color-input" value="${levelData.color}" data-level-index="${levelIndex}" style="background-color: ${levelData.color}; border: none; margin-top: 5px;">  
                        </td>` : ''}  
                        <td class="editable-cell"><div contenteditable="true" class="consequence-type" data-level-index="${levelIndex}" data-consequence-index="${consequenceIndex}" style="border: none;">${consequence.consequenceType}</div></td>  
                        <td class="editable-cell"><div contenteditable="true" data-level-index="${levelIndex}" data-consequence-index="${consequenceIndex}" data-field="impact" style="border: none;">${consequence.impact}</div></td>  
                    </tr>  
                `);
                    });
                });

                // Initialize Coloris on the new input fields  
                Coloris({
                    el: '.color-input',
                    theme: 'polaroid',
                    themeMode: 'dark',
                    wrap: true,
                    swatches: [
                        "#008000",
                        "#90EE90",
                        "#FFFF00",
                        "#FFA500",
                        "#FF0000"
                    ],
                });

                // Update background color of input on color change  
                $('.color-input').on('input', function () {
                    const levelIndex = $(this).data('level-index');
                    const selectedColor = $(this).val();
                    matrixData[levelIndex].color = selectedColor;
                    $(this).css('background-color', selectedColor);

                    // Update the color of the corresponding score and level cells  
                    $(`tr[data-level-index="${levelIndex}"] .score-cell`).css('background-color', selectedColor);
                    $(`tr[data-level-index="${levelIndex}"] .level-cell`).css('background-color', selectedColor);
                });
            };

            $('#add-level').click(function () {
                const newScore = matrixData.length > 0 ? matrixData[matrixData.length - 1].score + 1 : 1;
                const firstLevelConsequences = matrixData.length > 0 ? matrixData[0].consequences : [{ consequenceType: "New Type", impact: "New Impact" }];
                const newLevel = {
                    score: newScore,
                    level: "New Level",
                    color: "Choose Color",
                    consequences: firstLevelConsequences.map(consequence => ({ ...consequence }))
                };
                matrixData.push(newLevel);
                renderTable();
            });

            $('#add-consequence').click(function () {
                const newConsequence = { consequenceType: "New Type", impact: "New Impact" };
                matrixData.forEach(levelData => {
                    levelData.consequences.push(newConsequence);
                });
                renderTable();
            });

            $('#remove-consequence').click(function () {
                if (matrixData.length > 0 && matrixData[0].consequences.length > 0) {
                    matrixData.forEach(levelData => {
                        levelData.consequences.pop();
                    });
                    matrixData = matrixData.filter(levelData => levelData.consequences.length > 0);
                    renderTable();
                }
            });

            $('#matrix').on('input', '.level-text', function () {
                const levelIndex = $(this).data('level-index');
                matrixData[levelIndex].level = $(this).text();
            });

            $('#matrix').on('input', '.editable-cell div', function () {
                const levelIndex = $(this).data('level-index');
                const consequenceIndex = $(this).data('consequence-index');
                const field = $(this).data('field');
                matrixData[levelIndex].consequences[consequenceIndex][field] = $(this).text();
            });

            // Debounce function to limit the rate of function calls  
            const debounce = (func, delay) => {
                let debounceTimer;
                return function () {
                    const context = this;
                    const args = arguments;
                    clearTimeout(debounceTimer);
                    debounceTimer = setTimeout(() => func.apply(context, args), delay);
                };
            };

            // Add this to handle updates to the consequence types across all levels with debounce  
            $('#matrix').on('input', '.consequence-type', debounce(function () {
                const consequenceIndex = $(this).data('consequence-index');
                const newType = $(this).text();
                matrixData.forEach(levelData => {
                    levelData.consequences[consequenceIndex].consequenceType = newType;
                });
                renderTable();
            }, 300)); // Adjust the debounce delay as needed  

        };

		  

        this.save = function () {
            if (!_$bcMatrixInformationForm.valid()) {
                return;
            }

            
            var matrixJson = JSON.stringify(matrixData);
            var bcMatrix = _$bcMatrixInformationForm.serializeFormToObject();
            
            bcMatrix.JsonData = matrixJson

            
			
			 _modalManager.setBusy(true);
			 _bcMatrixesService.createOrEdit(
				bcMatrix
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCMatrixModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);