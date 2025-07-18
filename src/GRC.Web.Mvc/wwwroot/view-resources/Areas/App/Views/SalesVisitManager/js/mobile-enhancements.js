/* Sales Visit Manager - Mobile Enhancements */

(function () {
    'use strict';

    // Mobile detection
    var isMobile = window.innerWidth <= 768;
    var isTablet = window.innerWidth > 768 && window.innerWidth <= 1024;
    var isTouch = 'ontouchstart' in window || navigator.maxTouchPoints > 0;

    // Initialize mobile enhancements
    $(document).ready(function () {
        if (isMobile || isTablet) {
            initMobileEnhancements();
        }
        
        if (isTouch) {
            initTouchEnhancements();
        }
        
        initResponsiveTable();
        initMobileNavigation();
        initMobileModals();
        initMobileCharts();
        initMobileFilters();
        initSwipeGestures();
        initMobileForms();
        initMobileButtons();
        initMobileCards();
        initMobileSearch();
        initMobileNotifications();
        initMobileScroll();
    });

    // Window resize handler
    $(window).resize(function () {
        isMobile = window.innerWidth <= 768;
        isTablet = window.innerWidth > 768 && window.innerWidth <= 1024;
        
        if (isMobile || isTablet) {
            initMobileEnhancements();
        }
        
        handleResponsiveTable();
        handleMobileCharts();
    });

    function initMobileEnhancements() {
        // Add mobile-specific classes
        $('body').addClass('mobile-optimized');
        
        // Convert regular tables to mobile cards on small screens
        if (isMobile) {
            convertTablesToCards();
        }
        
        // Optimize button groups
        optimizeButtonGroups();
        
        // Add touch-friendly classes
        addTouchFriendlyClasses();
    }

    function initTouchEnhancements() {
        // Add touch-friendly classes
        $('body').addClass('touch-enabled');
        
        // Increase touch target sizes
        $('.btn').addClass('touch-friendly');
        $('.form-control').addClass('touch-friendly');
        
        // Add haptic feedback simulation
        $('.btn').on('touchstart', function () {
            $(this).addClass('btn-pressed');
            setTimeout(() => {
                $(this).removeClass('btn-pressed');
            }, 100);
        });
    }

    function initResponsiveTable() {
        // Make DataTables responsive
        if ($.fn.DataTable) {
            $.extend(true, $.fn.DataTable.defaults, {
                responsive: true,
                autoWidth: false,
                columnDefs: [
                    { responsivePriority: 1, targets: 0 },
                    { responsivePriority: 2, targets: -1 }
                ]
            });
        }
    }

    function handleResponsiveTable() {
        // Redraw DataTables on window resize
        $('.dataTable').each(function () {
            var table = $(this).DataTable();
            if (table) {
                table.columns.adjust().responsive.recalc();
            }
        });
    }

    function initMobileNavigation() {
        // Enhance mobile navigation
        $('.nav-tabs').each(function () {
            var $nav = $(this);
            
            if (isMobile) {
                // Make tabs scrollable on mobile
                $nav.addClass('nav-tabs-mobile');
                $nav.wrap('<div class="nav-tabs-container"></div>');
            }
        });
        
        // Add mobile menu toggle
        if (isMobile) {
            addMobileMenuToggle();
        }
    }

    function initMobileModals() {
        // Enhance modals for mobile
        $('.modal').each(function () {
            var $modal = $(this);
            
            if (isMobile) {
                $modal.addClass('modal-mobile');
                
                // Make modals full-screen on mobile
                $modal.find('.modal-dialog').addClass('modal-fullscreen-mobile');
                
                // Add close button to modal header
                if (!$modal.find('.modal-header .btn-close-mobile').length) {
                    $modal.find('.modal-header').append(
                        '<button type="button" class="btn btn-link btn-close-mobile" data-dismiss="modal">' +
                        '<i class="fa fa-times"></i>' +
                        '</button>'
                    );
                }
            }
        });
    }

    function initMobileCharts() {
        // Make charts responsive
        if (window.Chart) {
            Chart.defaults.responsive = true;
            Chart.defaults.maintainAspectRatio = false;
            
            // Customize chart options for mobile
            Chart.defaults.plugins.legend.position = isMobile ? 'bottom' : 'top';
            Chart.defaults.plugins.legend.labels.boxWidth = isMobile ? 12 : 15;
            Chart.defaults.plugins.legend.labels.fontSize = isMobile ? 10 : 12;
        }
    }

    function handleMobileCharts() {
        // Redraw charts on window resize
        if (window.Chart) {
            Chart.helpers.each(Chart.instances, function (chart) {
                chart.resize();
            });
        }
    }

    function initMobileFilters() {
        // Convert filter dropdowns to mobile-friendly versions
        if (isMobile) {
            $('.filter-dropdown').each(function () {
                var $dropdown = $(this);
                
                // Add mobile-specific classes
                $dropdown.addClass('filter-mobile');
                
                // Make dropdowns full-width on mobile
                $dropdown.find('.dropdown-menu').addClass('dropdown-menu-mobile');
            });
        }
    }

    function initSwipeGestures() {
        // Add swipe gesture support
        if (isTouch) {
            var startX, startY, distX, distY;
            
            $(document).on('touchstart', '.swipe-enabled', function (e) {
                var touch = e.originalEvent.touches[0];
                startX = touch.pageX;
                startY = touch.pageY;
            });
            
            $(document).on('touchmove', '.swipe-enabled', function (e) {
                e.preventDefault();
            });
            
            $(document).on('touchend', '.swipe-enabled', function (e) {
                var touch = e.originalEvent.changedTouches[0];
                distX = touch.pageX - startX;
                distY = touch.pageY - startY;
                
                if (Math.abs(distX) > Math.abs(distY)) {
                    if (distX > 50) {
                        $(this).trigger('swiperight');
                    } else if (distX < -50) {
                        $(this).trigger('swipeleft');
                    }
                }
            });
        }
    }

    function initMobileForms() {
        // Enhance forms for mobile
        if (isMobile) {
            $('.form-control').each(function () {
                var $input = $(this);
                
                // Add mobile-specific attributes
                if ($input.attr('type') === 'email') {
                    $input.attr('inputmode', 'email');
                }
                
                if ($input.attr('type') === 'tel') {
                    $input.attr('inputmode', 'tel');
                }
                
                if ($input.attr('type') === 'number') {
                    $input.attr('inputmode', 'numeric');
                }
            });
            
            // Add floating labels for better mobile UX
            addFloatingLabels();
        }
    }

    function initMobileButtons() {
        // Enhance buttons for mobile
        if (isMobile) {
            $('.btn-group').each(function () {
                var $group = $(this);
                
                // Convert button groups to vertical on mobile
                $group.addClass('btn-group-vertical-mobile');
            });
            
            // Add loading states
            $('.btn[data-loading-text]').on('click', function () {
                var $btn = $(this);
                var loadingText = $btn.data('loading-text');
                
                if (loadingText) {
                    $btn.data('original-text', $btn.html());
                    $btn.html('<i class="fa fa-spinner fa-spin"></i> ' + loadingText);
                    $btn.prop('disabled', true);
                }
            });
        }
    }

    function initMobileCards() {
        // Enhance cards for mobile
        if (isMobile) {
            $('.card').each(function () {
                var $card = $(this);
                
                // Add mobile-specific classes
                $card.addClass('card-mobile');
                
                // Add touch interaction
                if ($card.data('href')) {
                    $card.addClass('card-clickable');
                    $card.on('click', function () {
                        window.location.href = $card.data('href');
                    });
                }
            });
        }
    }

    function initMobileSearch() {
        // Enhance search for mobile
        if (isMobile) {
            $('.search-input').each(function () {
                var $input = $(this);
                
                // Add mobile-specific attributes
                $input.attr('autocomplete', 'off');
                $input.attr('autocorrect', 'off');
                $input.attr('autocapitalize', 'off');
                $input.attr('spellcheck', 'false');
                
                // Add search button
                if (!$input.next('.search-btn').length) {
                    $input.after('<button class="btn btn-primary search-btn" type="button"><i class="fa fa-search"></i></button>');
                }
            });
        }
    }

    function initMobileNotifications() {
        // Enhance notifications for mobile
        if (isMobile) {
            // Override default notification positioning
            if (abp && abp.notify) {
                abp.notify.info = function (message, title, options) {
                    options = options || {};
                    options.positionClass = 'toast-top-center';
                    options.timeOut = 3000;
                    toastr.info(message, title, options);
                };
                
                abp.notify.success = function (message, title, options) {
                    options = options || {};
                    options.positionClass = 'toast-top-center';
                    options.timeOut = 3000;
                    toastr.success(message, title, options);
                };
                
                abp.notify.warn = function (message, title, options) {
                    options = options || {};
                    options.positionClass = 'toast-top-center';
                    options.timeOut = 4000;
                    toastr.warning(message, title, options);
                };
                
                abp.notify.error = function (message, title, options) {
                    options = options || {};
                    options.positionClass = 'toast-top-center';
                    options.timeOut = 5000;
                    toastr.error(message, title, options);
                };
            }
        }
    }

    function initMobileScroll() {
        // Enhance scrolling for mobile
        if (isMobile) {
            // Add pull-to-refresh indication
            var isScrolling = false;
            var scrollTop = 0;
            
            $(window).on('scroll', function () {
                if (!isScrolling) {
                    isScrolling = true;
                    
                    requestAnimationFrame(function () {
                        scrollTop = $(window).scrollTop();
                        
                        // Add scroll classes
                        if (scrollTop > 50) {
                            $('body').addClass('scrolled');
                        } else {
                            $('body').removeClass('scrolled');
                        }
                        
                        isScrolling = false;
                    });
                }
            });
            
            // Add back-to-top button
            addBackToTopButton();
        }
    }

    // Helper functions
    function convertTablesToCards() {
        $('.table-responsive .table').each(function () {
            var $table = $(this);
            var $container = $table.closest('.table-responsive');
            
            // Skip if already converted
            if ($container.hasClass('converted-to-cards')) {
                return;
            }
            
            var $cardsContainer = $('<div class="mobile-cards-container"></div>');
            var headers = [];
            
            // Get headers
            $table.find('thead th').each(function () {
                headers.push($(this).text());
            });
            
            // Convert rows to cards
            $table.find('tbody tr').each(function () {
                var $row = $(this);
                var $card = $('<div class="card mobile-card"></div>');
                var $cardBody = $('<div class="card-body"></div>');
                
                $row.find('td').each(function (index) {
                    var $cell = $(this);
                    var header = headers[index];
                    var content = $cell.html();
                    
                    if (header && content) {
                        $cardBody.append('<div class="mobile-card-row"><strong>' + header + ':</strong> ' + content + '</div>');
                    }
                });
                
                $card.append($cardBody);
                $cardsContainer.append($card);
            });
            
            $container.append($cardsContainer);
            $container.addClass('converted-to-cards');
        });
    }

    function optimizeButtonGroups() {
        $('.btn-group').each(function () {
            var $group = $(this);
            
            if (isMobile) {
                $group.addClass('btn-group-mobile');
                
                // Convert to dropdown if too many buttons
                if ($group.find('.btn').length > 3) {
                    convertToDropdown($group);
                }
            }
        });
    }

    function addTouchFriendlyClasses() {
        $('.btn, .form-control, .nav-link, .dropdown-toggle').addClass('touch-friendly');
    }

    function addMobileMenuToggle() {
        if (!$('.mobile-menu-toggle').length) {
            $('body').prepend('<button class="mobile-menu-toggle btn btn-primary"><i class="fa fa-bars"></i></button>');
        }
    }

    function addFloatingLabels() {
        $('.form-group').each(function () {
            var $group = $(this);
            var $input = $group.find('.form-control');
            var $label = $group.find('.form-label');
            
            if ($input.length && $label.length) {
                $group.addClass('floating-label-group');
                $label.addClass('floating-label');
                
                $input.on('focus blur', function () {
                    $group.toggleClass('focused', this === document.activeElement);
                    $group.toggleClass('filled', this.value !== '');
                });
            }
        });
    }

    function addBackToTopButton() {
        if (!$('.back-to-top').length) {
            $('body').append('<button class="back-to-top btn btn-primary"><i class="fa fa-arrow-up"></i></button>');
        }
        
        $('.back-to-top').on('click', function () {
            $('html, body').animate({ scrollTop: 0 }, 300);
        });
    }

    function convertToDropdown($group) {
        var $dropdown = $('<div class="dropdown"></div>');
        var $toggle = $('<button class="btn btn-primary dropdown-toggle" data-toggle="dropdown">Actions</button>');
        var $menu = $('<div class="dropdown-menu"></div>');
        
        $group.find('.btn').each(function () {
            var $btn = $(this);
            var $item = $('<a class="dropdown-item" href="#">' + $btn.html() + '</a>');
            
            $item.on('click', function (e) {
                e.preventDefault();
                $btn.trigger('click');
            });
            
            $menu.append($item);
        });
        
        $dropdown.append($toggle);
        $dropdown.append($menu);
        $group.replaceWith($dropdown);
    }

    // Export functions for external use
    window.SalesVisitManagerMobile = {
        initMobileEnhancements: initMobileEnhancements,
        initTouchEnhancements: initTouchEnhancements,
        isMobile: function () { return isMobile; },
        isTablet: function () { return isTablet; },
        isTouch: function () { return isTouch; }
    };

})();