(function () {
    $(function () {
        // Initialize Risk Type Exposure Detail Modal
        var _riskTypeExposureModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/RiskTypeExposureDetailModal',
            modalClass: 'RiskTypeExposureDetailModal',
            modalSize: 'modal-xl'
        });

        var _$exposureDashboard = {
            init: function () {
                this.initializeTooltips();
                this.initializeTableSorting();
                this.colorCodeProgressBars();
                this.initializeDetailButtons();
            },

            initializeDetailButtons: function () {
                // Handle View Details button clicks
                $('.btn-view-risk-details').off('click').on('click', function (e) {
                    e.preventDefault();
                    var categoryId = $(this).data('category-id');
                    var categoryName = $(this).data('category-name');

                    _riskTypeExposureModal.open({
                        riskTypeId: categoryId,
                        riskTypeName: categoryName
                    });
                });
            },

            initializeTooltips: function () {
                // Add tooltips to exposure scores
                $('.exposure-score').each(function () {
                    var score = parseFloat($(this).find('.score-value').text());
                    var category = $(this).closest('tr').find('strong').first().text();
                    var tooltip = '';

                    if (score >= 80) {
                        tooltip = category + ': CRITICAL - Immediate attention required';
                    } else if (score >= 60) {
                        tooltip = category + ': HIGH - Mitigation plan needed';
                    } else if (score >= 40) {
                        tooltip = category + ': MEDIUM - Monitor closely';
                    } else {
                        tooltip = category + ': LOW - Well controlled';
                    }

                    $(this).attr('title', tooltip).tooltip();
                });

                // Add tooltips to progress bars
                $('.progress-container').each(function () {
                    var progressText = $(this).find('.progress-text').text().trim();
                    var openTasks = parseInt($(this).closest('tr').find('.badge-warning').text()) || 0;
                    var tooltip = 'Mitigation Progress: ' + progressText;

                    if (openTasks > 0) {
                        tooltip += ' (' + openTasks + ' tasks remaining)';
                    } else {
                        tooltip += ' (All tasks completed)';
                    }

                    $(this).attr('title', tooltip).tooltip();
                });
            },

            initializeTableSorting: function () {
                // Make table sortable (if using DataTables or similar)
                // For now, just add click handlers to headers
                $('.risk-exposure-table thead th').css('cursor', 'pointer');
            },

            colorCodeProgressBars: function () {
                // Color-code progress bars based on exposure score
                $('.category-row').each(function () {
                    var $row = $(this);
                    var score = parseFloat($row.find('.score-value').text());
                    var $progressBar = $row.find('.progress-bar-visual');

                    if (score >= 80) {
                        $progressBar.css('color', '#f64e60'); // Red
                    } else if (score >= 60) {
                        $progressBar.css('color', '#ffa800'); // Orange
                    } else if (score >= 40) {
                        $progressBar.css('color', '#ffc107'); // Yellow
                    } else {
                        $progressBar.css('color', '#1bc5bd'); // Green
                    }
                });
            },

            refresh: function () {
                abp.ui.setBusy();
                window.location.reload();
            }
        };

        // Initialize on page load
        _$exposureDashboard.init();

        // Refresh every 5 minutes (optional)
        // setInterval(function () {
        //     _$exposureDashboard.refresh();
        // }, 300000); // 5 minutes
    });
})();
