/* ------------------------------------------------------------------------------
*
*  # Template JS core
*
*  Core JS file with default functionality configuration
*
*  Version: 1.0
*  Latest update: Aug 1, 2015
*
* ---------------------------------------------------------------------------- */

limitlessJq(function() {


    // ========================================
    //
    // Layout
    //
    // ========================================


    // Calculate page container height
    // -------------------------

    // Window height - navbars heights
    function containerHeight() {
        var availableHeight = limitlessJq(window).height() - limitlessJq('body > .navbar').outerHeight() - limitlessJq('body > .navbar + .navbar').outerHeight() - limitlessJq('body > .navbar + .navbar-collapse').outerHeight();

        limitlessJq('.page-container').attr('style', 'min-height:' + availableHeight + 'px');
    }




    // ========================================
    //
    // Heading elements
    //
    // ========================================


    // Heading elements toggler
    // -------------------------

    // Add control button toggler to page and panel headers if have heading elements
    limitlessJq('.panel-heading, .page-header-content, .panel-body').has('> .heading-elements').append('<a class="heading-elements-toggle"><i class="icon-menu"></i></a>');


    // Toggle visible state of heading elements
    limitlessJq('.heading-elements-toggle').on('click', function() {
        limitlessJq(this).parent().children('.heading-elements').toggleClass('visible');
    });



    // ========================================
    //
    // Element controls
    //
    // ========================================


    // Collapse elements
    // -------------------------

    //
    // Panels
    //

    // Hide if collapsed by default
    limitlessJq('.panel-collapsed').children('.panel-heading').nextAll().hide();


    // Rotate icon if collapsed by default
    limitlessJq('.panel-collapsed').find('[data-action=collapse]').children('i').addClass('rotate-180');


    // Collapse on click
    limitlessJq('.panel [data-action=collapse]').click(function (e) {
        e.preventDefault();
        var limitlessJqpanelCollapse = limitlessJq(this).parent().parent().parent().parent().nextAll();
        limitlessJq(this).parents('.panel').toggleClass('panel-collapsed');
        limitlessJq(this).toggleClass('rotate-180');

        containerHeight(); // recalculate page height

        limitlessJqpanelCollapse.slideToggle(150);
    });



    // Remove elements
    // -------------------------

    // Panels
    limitlessJq('.panel [data-action=close]').click(function (e) {
        e.preventDefault();
        var limitlessJqpanelClose = limitlessJq(this).parent().parent().parent().parent().parent();

        containerHeight(); // recalculate page height

        limitlessJqpanelClose.slideUp(150, function() {
            limitlessJq(this).remove();
        });
    });



    // ========================================
    //
    // Main navigation
    //
    // ========================================


    // Main navigation
    // -------------------------

    // Add 'active' class to parent list item in all levels
    limitlessJq('.navigation').find('li.active').parents('li').addClass('active');

    // Hide all nested lists
    limitlessJq('.navigation').find('li').not('.active, .category-title').has('ul').children('ul').addClass('hidden-ul');

    // Highlight children links
    limitlessJq('.navigation').find('li').has('ul').children('a').addClass('has-ul');

    // Add active state to all dropdown parent levels
    limitlessJq('.dropdown-menu:not(.dropdown-content), .dropdown-menu:not(.dropdown-content) .dropdown-submenu').has('li.active').addClass('active').parents('.navbar-nav .dropdown, .navbar-nav .dropup').addClass('active');


    // Collapsible functionality
    // -------------------------

    // Main navigation
    limitlessJq('.navigation-main').find('li').has('ul').children('a').on('click', function (e) {
        e.preventDefault();

        // Collapsible
        limitlessJq(this).parent('li').not('.disabled').not(limitlessJq('.sidebar-xs').not('.sidebar-xs-indicator').find('.navigation-main').children('li')).toggleClass('active').children('ul').slideToggle(250);

        // Accordion
        if (limitlessJq('.navigation-main').hasClass('navigation-accordion')) {
            limitlessJq(this).parent('li').not('.disabled').not(limitlessJq('.sidebar-xs').not('.sidebar-xs-indicator').find('.navigation-main').children('li')).siblings(':has(.has-ul)').removeClass('active').children('ul').slideUp(250);
        }
    });

        
    // Alternate navigation
    limitlessJq('.navigation-alt').find('li').has('ul').children('a').on('click', function (e) {
        e.preventDefault();

        // Collapsible
        limitlessJq(this).parent('li').not('.disabled').toggleClass('active').children('ul').slideToggle(200);

        // Accordion
        if (limitlessJq('.navigation-alt').hasClass('navigation-accordion')) {
            limitlessJq(this).parent('li').not('.disabled').siblings(':has(.has-ul)').removeClass('active').children('ul').slideUp(200);
        }
    }); 




    // ========================================
    //
    // Sidebars
    //
    // ========================================


    // Sidebar controls
    // -------------------------

    // Disable click in disabled navigation items
    limitlessJq(document).on('click', '.navigation .disabled a', function (e) {
        e.preventDefault();
    });


    // Adjust page height on sidebar control button click
    limitlessJq(document).on('click', '.sidebar-control', function (e) {
        containerHeight();
    });


    // Hide main sidebar in Dual Sidebar
    limitlessJq(document).on('click', '.sidebar-main-hide', function (e) {
        e.preventDefault();
        limitlessJq('body').toggleClass('sidebar-main-hidden');
    });


    // Hide detached sidebar
    limitlessJq(document).on('click', '.sidebar-detached-hide', function (e) {
        e.preventDefault();
        limitlessJq('body').toggleClass('sidebar-detached-hidden');
    });


    // Mobile sidebar controls
    // -------------------------

    // Toggle main sidebar
    limitlessJq('.sidebar-mobile-main-toggle').on('click', function (e) {
        e.preventDefault();
        limitlessJq('body').toggleClass('sidebar-mobile-main').removeClass('sidebar-mobile-secondary sidebar-mobile-opposite sidebar-mobile-detached');
    });


    // Toggle detached sidebar
    limitlessJq('.sidebar-mobile-detached-toggle').on('click', function (e) {
        e.preventDefault();
        limitlessJq('body').toggleClass('sidebar-mobile-detached').removeClass('sidebar-mobile-main sidebar-mobile-secondary sidebar-mobile-opposite');
    });



    // Mobile sidebar setup
    // -------------------------

    limitlessJq(window).on('resize', function() {
        setTimeout(function() {
            containerHeight();
            
            if(limitlessJq(window).width() <= 768) {

                // Add mini sidebar indicator
                limitlessJq('body').addClass('sidebar-xs-indicator');

                // Place detached sidebar before content
                limitlessJq('.sidebar-detached').insertBefore('.content-wrapper');
            }
            else {

                // Remove mini sidebar indicator
                limitlessJq('body').removeClass('sidebar-xs-indicator');

                // Remove all mobile sidebar classes
                limitlessJq('body').removeClass('sidebar-mobile-main sidebar-mobile-secondary sidebar-mobile-detached sidebar-mobile-opposite');

                // Revert left detached position
                if(limitlessJq('body').hasClass('has-detached-left')) {
                    limitlessJq('.sidebar-detached').insertBefore('.container-detached');
                }

                // Revert right detached position
                else if(limitlessJq('body').hasClass('has-detached-right')) {
                    limitlessJq('.sidebar-detached').insertAfter('.container-detached');
                }
            }
        }, 100);
    }).resize();


//    limitlessJq('select').select2({
//        placeholder: 'Select an option'
//});

//    limitlessJq.fn.select2.defaults.set("theme", "classic");

});
