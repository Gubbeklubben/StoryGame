let hasUnsavedChanges = false;

// Show the "Save Changes" button and hide the "All changes saved" status
function showSaveChangesButton() {
    if (hasUnsavedChanges) return;
    hasUnsavedChanges = true;
    $('#save-changes-button').removeClass('d-none');
    $('#entity-save-status').addClass('d-none');
}

// Update "Choice 1", "Choice 2" ... etc. after deletion
function updateChoiceLabels() {
    $('#choices-container .choice').each(function(index) {
        $(this).find('label').first().text('Choice ' + (index + 1));
    });
}        

// Generic reindexer for a collection container.
// token is the collection name, e.g. 'Choices' or 'Statements'
function reindexCollection($list, token) {
    const nameRegex = new RegExp(token + '\\[\\d+\\]', 'g');
    
    $list.children().each(function(index) {

        // update input/select/textarea names
        $(this).find('input, select, textarea').each(function() {
            let name = $(this).attr('name');
            if (!name) return;
            name = name.replace(nameRegex, token + '[' + index + ']');
            $(this).attr('name', name);
        });

        // update data-prefix attributes (used by applyDataPrefix)
        $(this).find('[data-prefix]').each(function() {
            let prefix = $(this).data('prefix');
            if (!prefix) return;
            prefix = prefix.replace(nameRegex, token + '[' + index + ']');
            $(this).data('prefix', prefix);
        });
    });
}

// Utility function for adding the correct Razor name prefixes to dynamically added elements
function applyDataPrefix($container, prefix) {
    $container.data('prefix', prefix);
    $container.find('[data-prefix]').each(function() {
        const $list = $(this);
        const listPrefix = $list.data('prefix');
        $list.data('prefix', prefix + '.' + listPrefix);
    });
    $container.find('input, textarea, select').each(function() {
        const $input = $(this);
        const name = $input.attr('name');
        if (!name) return;
        $input.attr('name', prefix + '.' + name);
    });
}

$(document).ready(function() {
    // Choices come unindexed from the server, so we need to label them correctly
    updateChoiceLabels();

    // If there are validation errors, it means the user's changes were not saved.
    // Communicate that there are unsaved changes by showing the save changes button
    if ($('.field-validation-error').length > 0) {
        showSaveChangesButton();
    }

    const $form = $('#update-story-act-form');

    // On any input change, show save changes button
    $form.on('input change', 'input, textarea, select', function() {
        showSaveChangesButton();
    });

    // On form submit, disable unsaved changes warning and change button text
    $form.on('submit', function() {
        hasUnsavedChanges = false;
        $('#save-changes-button').text('Saving \u2026').prop('disabled', true);
    });

    // Warn user about unsaved changes when navigating away
    $(window).on('beforeunload', function(e) {
        if (hasUnsavedChanges) {
            e.preventDefault();
            e.returnValue = '';
            return '';
        }
    });

    $(window).on('focus', function() {
        // User stayed on page after canceling navigation
        hideLoader();
    });

    // Add new choice button
    $('#add-choice-button').on('click', function() {
        const choicesContainer = $('#choices-container');
        const template = document.querySelector('#choice-template');
        if (!template) return;

        const $newChoice = $(template.innerHTML);
        applyDataPrefix($newChoice, 'Choices[0]'); // Reindexing will insert the correct index
        choicesContainer.append($newChoice);

        reindexCollection(choicesContainer, 'Choices');
        updateChoiceLabels();
        showSaveChangesButton();
    });

    // Delete choice button
    $form.on('click', '.delete-choice-button', function() {
        $(this).closest('.choice').remove();

        reindexCollection($('#choices-container'), 'Choices');
        updateChoiceLabels();
        showSaveChangesButton();
    });

    // Add new statement button
    $form.on('click', '.add-statement-button', function() {
        const $list = $(this).closest('.statement-list-controls').next('.statement-list');

        const template = document.querySelector('#statement-type-template');
        if (!template) return;

        const $newFields = $(template.innerHTML);
        const prefix = $list.data('prefix');
        applyDataPrefix($newFields, `${prefix}[0]`); // Reindexing will insert the correct index
        $list.append($newFields);

        reindexCollection($list, 'Statements');
        showSaveChangesButton();
    });

    // Delete statement button
    $form.on('click', '.delete-statement-button', function() {
        const $stmt = $(this).closest('.statement');
        const $list = $stmt.closest('.statement-list');
        $stmt.remove();

        reindexCollection($list, 'Statements');
        showSaveChangesButton();
    });

    // Insert correct HTML when user chooses a different statement type
    $form.on('change', '.statement-type-dropdown', function() {
        const type = $(this).val();

        // Get template innerHTML
        const template = document.querySelector(`#${type}-template`);
        if (!template) return;

        const statement = $(this).closest('.statement');

        // Remove old statement property fields
        statement.find('.statement-property').remove();

        // Create a container div from template content
        const $newFields = $(template.innerHTML);

        // Insert after dropdown
        statement.append($newFields);

        // Apply prefix to all new inputs
        applyDataPrefix($newFields, statement.data('prefix'));
    });

    // Update destination for "Go to Story Act" jump buttons when destination changes
    $form.on('change', '.goto-story-act-dropdown', function() {
        const targetActId = $(this).val();
        const $button = $(this).siblings('.goto-story-act-button');                
        
        // Update href with new storyActId parameter
        let u = new URL($button.attr('href'), location.origin);
        u.searchParams.set('storyActId', targetActId);
        $button.attr('href', u.pathname + '?' + u.searchParams.toString());

        // Toggle button disabled state if the blank option was selected
        if (targetActId === 0) {
            $button.addClass('disabled');
        } else {
            $button.removeClass('disabled');
        }
    });
});