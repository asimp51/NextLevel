(function ($) {
    app.modals.ControlEffectivenessModal = function () {
        var _modalManager;
        var effectivenessChart = null;

        // Reference to parent window's currentEffectivenessRow
        var getSourceRow = function() {
            return window.currentEffectivenessRow;
        };

        this.init = function (modalManager) {
            _modalManager = modalManager;

            // Clear previous quickRating data to ensure fresh state for each modal open
            $('#controlEffectivenessModal').removeData('quickRating');

            // Destroy previous chart if exists and initialize new one
            destroyChart();

            // Unbind previous event handlers before binding new ones to prevent duplicates
            $(document).off('change', 'input[name="assessmentMode"]');
            $(document).off('change', '.quick-rating-radio');
            $(document).off('change', '.control-eval-answer');

            // Bind assessment mode toggle
            $(document).on('change', 'input[name="assessmentMode"]', function() {
                var mode = $(this).val();
                if (mode === 'quick') {
                    $('#quickAssessmentSection').show();
                    $('#advancedAssessmentSection').hide();
                } else {
                    $('#quickAssessmentSection').hide();
                    $('#advancedAssessmentSection').show();
                }
            });

            // Bind quick assessment radio buttons (traffic light)
            $(document).on('change', '.quick-rating-radio', function() {
                var score = parseInt($(this).val()); // 4,3,2,1

                // Get rating info
                const ratingInfo = mapScoreToRating(score);
                const ratingText = ratingInfo.rating;
                const color = ratingInfo.color;

                // Get lighter background color based on selection
                var bgColor = '#fff'; // default white
                if (score === 4) bgColor = '#d4edda'; // light green
                else if (score === 3) bgColor = '#fff3cd'; // light yellow
                else if (score === 2) bgColor = '#ffe5d0'; // light orange
                else if (score === 1) bgColor = '#f8d7da'; // light red

                // Update traffic light background
                $('.traffic-light').css('background-color', bgColor);

                // Update display
                $('#totalScore').text(score);
                $('#effectivenessRating').text(ratingText);

                // Update the Highchart
                updateChart(score, ratingText, color);

                // Store for save
                $('#controlEffectivenessModal').data('quickRating', score);
            });

            // Bind advanced assessment answer changes
            $(document).on('change', '.control-eval-answer', function() {
                updateScore();
            });

            // Read existing rating from server-rendered checked radio button (set in view based on Model.ControlLimit)
            var existingRating = $('input[name="quickRating"]:checked').val();

            // Wait for DOM to be ready before initializing chart
            setTimeout(function() {
                initializeChart();

                // After chart is initialized, set up the existing value if present
                if (existingRating) {
                    var score = parseInt(existingRating);
                    const ratingInfo = mapScoreToRating(score);

                    // Set background color based on existing score
                    var bgColor = '#fff';
                    if (score === 4) bgColor = '#d4edda'; // light green
                    else if (score === 3) bgColor = '#fff3cd'; // light yellow
                    else if (score === 2) bgColor = '#ffe5d0'; // light orange
                    else if (score === 1) bgColor = '#f8d7da'; // light red
                    $('.traffic-light').css('background-color', bgColor);

                    // Update chart with existing value
                    setTimeout(function() {
                        updateChart(score, ratingInfo.rating, ratingInfo.color);
                    }, 50);

                    // Store for save
                    $('#controlEffectivenessModal').data('quickRating', score);
                } else {
                    // No existing rating - reset to default state
                    $('.traffic-light').css('background-color', '#fff');
                    $('#totalScore').text('0');
                    $('#effectivenessRating').text('Not Evaluated');
                }
            }, 100);
        };

        // Update score display and chart based on current answers
        var updateScore = function() {
            var totalScore = 0;

            $('.control-eval-answer').each(function() {
                totalScore += parseInt($(this).val());
            });

            $('#totalScore').text(totalScore);

            // Use the 4-level mapping
            const ratingInfo = mapScoreToRating(totalScore);
            const rating = ratingInfo.rating;
            const color = ratingInfo.color;

            $('#effectivenessRating').text(rating);

            // Update the Highchart
            updateChart(totalScore, rating, color);
        };

        // Map score (0-4) to rating text and color
        var mapScoreToRating = function(score) {
            if (score === 4) return { rating: 'Strong', color: '#28a745' };
            else if (score === 3) return { rating: 'Moderate', color: '#ffc107' };
            else if (score === 2) return { rating: 'Weak', color: '#fd7e14' };
            else if (score === 1) return { rating: 'Ineffective', color: '#dc3545' };
            else return { rating: 'Not Evaluated', color: '#6c757d' };
        };

        // Destroy existing chart
        var destroyChart = function() {
            if (effectivenessChart) {
                try {
                    effectivenessChart.destroy();
                } catch (e) {
                    // Chart may already be destroyed
                }
                effectivenessChart = null;
            }
            // Also clear the container
            var chartContainer = document.querySelector("#effectivenessChart");
            if (chartContainer) {
                chartContainer.innerHTML = '';
            }
        };

        // Initialize Highcharts solidgauge for effectiveness visualization
        var initializeChart = function() {
            var chartContainer = document.querySelector("#effectivenessChart");
            if (!chartContainer) {
                console.warn('Chart container #effectivenessChart not found');
                return;
            }

            try {
                effectivenessChart = Highcharts.chart('effectivenessChart', {
                    chart: { type: 'solidgauge', height: 250 },
                    title: null, credits: { enabled: false },
                    pane: { center: ['50%', '70%'], size: '120%', startAngle: -90, endAngle: 90,
                        background: { backgroundColor: '#f0f0f0', innerRadius: '70%', outerRadius: '100%', shape: 'arc', borderWidth: 0 }
                    },
                    tooltip: { enabled: false },
                    yAxis: { min: 0, max: 100, lineWidth: 0, tickWidth: 0, minorTickInterval: null, labels: { enabled: false }, stops: [[1, '#dc3545']] },
                    plotOptions: { solidgauge: { innerRadius: '70%', rounded: true,
                        dataLabels: { y: -25, borderWidth: 0, useHTML: true,
                            format: '<div style="text-align:center"><span style="font-size:28px;font-weight:bold;color:#dc3545">{y}%</span><br/><span style="font-size:16px;color:#6c757d">Not Evaluated</span></div>'
                        }
                    } },
                    series: [{ name: 'Effectiveness', data: [0], color: '#dc3545' }]
                });
            } catch (e) {
                console.error('Error initializing Highcharts gauge:', e);
            }
        };

        // Update chart with new score
        var updateChart = function(score, rating, color) {
            if (effectivenessChart) {
                var percentage = Math.round((score / 4) * 100);

                try {
                    // Destroy and recreate with new values
                    effectivenessChart.destroy();
                    effectivenessChart = Highcharts.chart('effectivenessChart', {
                        chart: { type: 'solidgauge', height: 250 },
                        title: null, credits: { enabled: false },
                        pane: { center: ['50%', '70%'], size: '120%', startAngle: -90, endAngle: 90,
                            background: { backgroundColor: '#f0f0f0', innerRadius: '70%', outerRadius: '100%', shape: 'arc', borderWidth: 0 }
                        },
                        tooltip: { enabled: false },
                        yAxis: { min: 0, max: 100, lineWidth: 0, tickWidth: 0, minorTickInterval: null, labels: { enabled: false }, stops: [[1, color]] },
                        plotOptions: { solidgauge: { innerRadius: '70%', rounded: true,
                            dataLabels: { y: -25, borderWidth: 0, useHTML: true,
                                format: '<div style="text-align:center"><span style="font-size:28px;font-weight:bold;color:' + color + '">' + percentage + '%</span><br/><span style="font-size:16px;color:' + color + '">' + rating + '</span></div>'
                            }
                        } },
                        series: [{ name: 'Effectiveness', data: [percentage], color: color }]
                    });
                } catch (e) {
                    console.error('Error updating chart:', e);
                }
            }
        };

        this.save = function () {
            const controlId = $('#modalControlId').val();
            const isMitigation = $('#modalIsMitigation').val() === 'true';
            const assessmentMode = $('input[name="assessmentMode"]:checked').val();

            let score;
            if (assessmentMode === 'quick') {
                score = $('#controlEffectivenessModal').data('quickRating');
                if (!score) {
                    abp.notify.warn('Please select a rating');
                    return;
                }
            } else {
                score = parseInt($('#totalScore').text());
            }

            // Get all form values
            var controlName = $('#controlName').val();
            var controlCategory = $('#controlCategory').val();
            var controlType = $('#controlType').val();
            var controlFrequency = $('#controlFrequency').val();
            var controlImpact = $('#controlImpact').val();

            // Get responsibility from Syncfusion dropdown
            var responsibilityTree = ej.base.getComponent(document.getElementById('responsibility'), 'dropdowntree');
            var selectedValue = responsibilityTree ? responsibilityTree.value[0] : null;
            var responsibilityValue = selectedValue ? selectedValue.split('-')[1] : '';

            // Get the source row from parent window
            var row = getSourceRow();

            if (!row) {
                abp.notify.error('Error: Source row not found');
                return;
            }

            // UPDATE HIDDEN FIELDS in the repeater row
            row.find('.control-effectiveness-controlname').val(controlName);
            row.find('.control-effectiveness-category').val(controlCategory);
            row.find('.control-effectiveness-type').val(controlType);
            row.find('.control-effectiveness-frequency').val(controlFrequency);
            row.find('.control-effectiveness-impact').val(controlImpact);
            row.find('.control-effectiveness-responsibility').val(responsibilityValue);
            row.find('.control-effectiveness-assessmentmode').val(assessmentMode);
            row.find('.control-effectiveness-q1').val($('[data-question="1"]').val() || '0');
            row.find('.control-effectiveness-q2').val($('[data-question="2"]').val() || '0');
            row.find('.control-effectiveness-q3').val($('[data-question="3"]').val() || '0');
            row.find('.control-effectiveness-q4').val($('[data-question="4"]').val() || '0');
            row.find('.control-effectiveness-limit').val(score);

            // UPDATE BADGE in UI
            var badgeColor = score == 4 ? 'success' : score == 3 ? 'warning' : score == 2 ? 'orange' : 'danger';
            var ratingText = score == 4 ? 'Strong' : score == 3 ? 'Moderate' : score == 2 ? 'Weak' : 'Ineffective';

            // UPDATE IMPACT ICON in UI
            var impactIcon = controlImpact == '1' ? '⊘ N' : controlImpact == '2' ? '↓ L' : controlImpact == '3' ? '↓ C' : '↓ B';
            var impactColor = 'badge border border-secondary text-secondary';

            // Find the badge element
            var badgeElement;
            if (controlId && controlId !== '0') {
                badgeElement = row.find('#effectivenessBadge_' + controlId);
            } else {
                badgeElement = row.find('.effectivenessBadge');
            }

            // Check if badge is a container div or the span itself
            if (badgeElement.is('div')) {
                // Default.cshtml structure: div.effectivenessBadge contains span.badge
                var badgeHtml = '<span class="badge badge-' + badgeColor + '" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">' +
                                ratingText + '</span> ' +
                                '<span class="' + impactColor + '" style="font-size: 0.85rem; padding: 0.4rem 0.6rem; margin-left: 4px;">' +
                                impactIcon + '</span>';
                badgeElement.html(badgeHtml);
            } else if (badgeElement.is('span')) {
                // GetExistingControl/GetMitigationControl structure: span.badge.effectivenessBadge
                badgeElement.removeClass('badge-secondary badge-success badge-warning badge-orange badge-danger')
                            .addClass('badge-' + badgeColor)
                            .text(ratingText);

                // Add impact icon badge after effectiveness badge
                var impactBadge = '<span class="' + impactColor + '" style="font-size: 0.85rem; padding: 0.35rem 0.6rem; margin-left: 4px;">' + impactIcon + '</span>';
                badgeElement.after(impactBadge);
            }

            // Update ExistingControl display with weakest control
            if (typeof window.updateExistingControl === 'function') {
                window.updateExistingControl();
            }

            // Destroy chart before closing modal
            destroyChart();

            // Close modal
            _modalManager.close();
            abp.notify.success('Effectiveness evaluation saved. Click Save button to persist changes.');
        };
    };
})(jQuery);
