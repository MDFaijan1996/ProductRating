let filterCount = 0;
let groupCount = 0;

function addFilterRow() {
    filterCount++;
    groupCount = $('.filter-group').length;

    let $lastGroup = $('.filter-group:last');

    // Append to the last group unless the last condition is explicitly "or"
    if (groupCount === 0) {
        groupCount++;
        $('#filterContainer').append(`
             <div class="filter-group" id="filterGroup_${groupCount}"  data-index="0">
                        <div class="filter-row" id="filterRow_${filterCount}"></div>
                    </div>
            `);
    } else {
        $lastGroup.append(`
                    <div class="filter-row" id="filterRow_${filterCount}"></div>
                `);
    }

    // let $currentGroup = $(`#filterGroup_${groupCount}`);
    let filterRowsInGroup = $lastGroup.find('.filter-row').length;

    // Add "and/or" dropdown if this is not the first filter in the group
    if (filterRowsInGroup > 1) {
        let conditionSelectHtml = `
                    <select class="form-select condition-select" onchange="handleConditionChange(this)">
                        <option value="and" selected>and</option>
                        <option value="or">or</option>
                    </select>
                `;
        $lastGroup.find(`#filterRow_${filterCount}`).before(conditionSelectHtml);
    }

    // Add filter row content
    let filterRowHtml = `
                <input type="hidden" class="form-control data-index" name="FilterGroups[${groupCount - 1}].Filters.index" value="${filterRowsInGroup}" placeholder="Enter value">

                <div class="filter-dropdown dropdown">
                    <button class="btn btn-light dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                        Choose one...
                    </button>
                    <ul class="dropdown-menu" id="filterDropdownMenu">
                        <li><input type="text" class="form-control py-1 px-2 FilterSearch" style="font-size:1rem;" placeholder="Search..." data-value="filterRow_${filterCount}" id="filterSearchInput_${filterCount}"></li>
                        <li><optgroup label="Contacts">
                            ${Object.keys(filterOptionsData['Contacts']).map(key => `<li><a class="dropdown-item" href="#" data-value1="filterRow_${filterCount}" data-value2 = "${filterRowsInGroup}" data-value="${key}">${key}</a></li>`).join('')}
                        </optgroup></li>
                        <li><optgroup label="Customer Behavior and Action">
                            ${Object.keys(filterOptionsData['Customer Behavior and Action']).map(key => `<li><a class="dropdown-item" href="#" data-value1="filterRow_${filterCount}" data-value2 = "${filterRowsInGroup}" data-value="${key}">${key}</a></li>`).join('')}
                        </optgroup></li>
                    </ul>
                </div>
                <select class="form-select operator-select" name="FilterGroups[${groupCount - 1}].Filters[${filterRowsInGroup}].Operator">
                    <option value="equals">equals</option>
                    <option value="contains">contains</option>
                    <option value="greater">greater than</option>
                    <option value="empty">empty</option>
                </select>
                <div class="value-container">
                    <input type="text" class="form-control value-input" name="FilterGroups[${groupCount - 1}].Filters[${filterRowsInGroup}].Value" placeholder="Enter value">
                </div>
                <input type="hidden" name="FilterGroups[${groupCount - 1}].Filters[${filterRowsInGroup}].Field" class="field-input" value="">
                <button type="button" class="btn btn-outline-danger remove-btn" data-value="filterRow_${filterCount}"><i class="fas fa-trash"></i></button>
            `;

    $(`#filterRow_${filterCount}`).html(filterRowHtml);


    $(`#filterSearchInput_${filterCount}`).click(function (e) {
        e.stopPropagation();
    });
}

function handleConditionChange(select) {
    let $select = $(select);
    let condition = $select.val();
    let $currentRow = $select.next('.filter-row');

    let $currentGroup = $select.closest('.filter-group');

    if (condition === 'or' && $currentRow.length) {
        debugger;
        groupCount++;
        let rowId = $currentRow.attr('id');
        let newGroupHtml = `
                    <div class="filter-group" id="filterGroup_${groupCount}" data-index="${groupCount - 1}">
                        <span>OR</span>
                    </div>
                `;
        $currentGroup.after(newGroupHtml);

        var $nextCondition = $currentRow.next('.condition-select');

        $currentRow.appendTo(`#filterGroup_${groupCount}`);
        $select.remove();

        // Update indices for the moved row
        let $movedRow = $(`#${rowId}`);
        $movedRow.find('.dropdown-item').attr('data-value2', `0`);
        $movedRow.find('.data-index').attr('name', `FilterGroups[${groupCount - 1}].Filters.index`);
        $movedRow.find('.data-index').val(0);
        $movedRow.find('.operator-select').attr('name', `FilterGroups[${groupCount - 1}].Filters[0].Operator`);
        $movedRow.find('.value-input').attr('name', `FilterGroups[${groupCount - 1}].Filters[0].Value`);
        $movedRow.find('.field-input').attr('name', `FilterGroups[${groupCount - 1}].Filters[0].Field`);

        var i = 1;
        while ($nextCondition.length) {
            let $nextRow = $nextCondition.next('.filter-row');
            $nextCondition.appendTo(`#filterGroup_${groupCount}`);

            $nextCondition = $nextRow.next('.condition-select');
            $nextRow.appendTo(`#filterGroup_${groupCount}`);

            $nextRow.find('.dropdown-item').attr('data-value2', `${i}`);
            $nextRow.find('.data-index').attr('name', `FilterGroups[${groupCount - 1}].Filters.index`);
            $nextRow.find('.data-index').val(i);
            $nextRow.find('.operator-select').attr('name', `FilterGroups[${groupCount - 1}].Filters[${i}].Operator`);
            $nextRow.find('.value-input').attr('name', `FilterGroups[${groupCount - 1}].Filters[${i}].Value`);
            $nextRow.find('.field-input').attr('name', `FilterGroups[${groupCount - 1}].Filters[${i}].Field`);
            i++;
            filterCount++;
        }
    }
    //  else if (condition === 'and' && $currentGroup.next('.filter-group').length) {
    //     debugger;
    //     let $nextGroup = $currentGroup.next('.filter-group');
    //     let $nextRows = $nextGroup.find('.filter-row');
    //     let $nextCondition = $nextGroup.find('.condition-select:first');

    //     if ($nextRows.length) {
    //         $nextRows.each(function(index) {
    //             let $row = $(this);
    //             $row.appendTo($currentGroup);
    //             let newFilterIndex = $currentGroup.find('.filter-row').length - 1;
    //             $row.find('.operator-select').attr('name', `FilterGroups[${$currentGroup.attr('id').split('_')[1] - 1}].Filters[${newFilterIndex}].Operator`);
    //             $row.find('.value-input').attr('name', `FilterGroups[${$currentGroup.attr('id').split('_')[1] - 1}].Filters[${newFilterIndex}].Value`);
    //             $row.find('.field-input').attr('name', `FilterGroups[${$currentGroup.attr('id').split('_')[1] - 1}].Filters[${newFilterIndex}].Field`);
    //             if (index > 0 || $currentGroup.find('.filter-row').length > 1) {
    //                 $row.before(`<select class="form-select condition-select" onchange="handleConditionChange(this)"><option value="and" selected>and</option><option value="or">or</option></select>`);
    //             }
    //         });
    //         $nextCondition.remove();
    //         $nextGroup.remove();
    //         groupCount--;
    //     }
    // }
}

function renderFilterInput(rowId, field, RowCount, existingValue = '', MultipleValue = '') {
    let $valueContainer = $(`#${rowId} .value-container`);
    $valueContainer.empty();

    let filter = null;
    for (let category in filterOptionsData) {
        if (field in filterOptionsData[category]) {
            filter = filterOptionsData[category][field];
            break;
        }
    }

    if (!filter) return;

    let groupIndex = $(`#${rowId}`).closest('.filter-group').attr('id').split('_')[1] - 1;

    if (filter.type === 'text') {
        $valueContainer.append(`<input type="text" class="form-control value-input" name="FilterGroups[${groupIndex}].Filters[${RowCount}].Value" value="${existingValue}" placeholder="Enter value">`);
    } else if (filter.type === 'date') {
        $valueContainer.append(`<input type="date" class="form-control value-input" name="FilterGroups[${groupIndex}].Filters[${RowCount}].Value" value="${existingValue}">`);
    } else if (filter.type === 'dropdown') {
        let optionsHtml = filter.options.map(opt => `<option value="${opt}" ${opt === existingValue ? 'selected' : ''}>${opt}</option>`).join('');
        $valueContainer.append(`<select class="form-select value-input" name="FilterGroups[${groupIndex}].Filters[${RowCount}].Value">${optionsHtml}</select>`);
    }
    else if (filter.type === 'multiselect') {
        // Ensure existingValue is an array
        const existingValues = Array.isArray(MultipleValue) ? MultipleValue : [MultipleValue || ''];
        let optionsHtml = filter.options.map(opt =>
            `<option value="${opt}" ${existingValues.includes(opt) ? 'selected' : ''}>${opt}</option>`
        ).join('');
        $valueContainer.append(`<select class="form-select value-input select-search" multiple name="FilterGroups[${groupIndex}].Filters[${RowCount}].Value2">${optionsHtml}</select>`);
    }

    // Ensure uniform height
    $valueContainer.find('.value-input').css('height', '38px');
    $('.select-search').select2({
        placeholder: "Choose one or more...",
    });
}

// Event handlers
$(document).on('click', `.dropdown-item`, function (e) {
    e.preventDefault();
    debugger;
    var FilterValue = $(this).data('value1');
    var DataValue = $(this).data('value2');
    let $button = $('#' + FilterValue + ' .dropdown-item').closest('.dropdown').find('.dropdown-toggle');
    let fieldValue = $(this).data('value');
    $button.text($(this).text());
    $('#' + FilterValue + ' .field-input').val(fieldValue);
    renderFilterInput(FilterValue, fieldValue, DataValue);
});

$(document).on('click', `.remove-btn`, function (e) {
    debugger;
    var FilterValue = $(this).data('value');
    let $row = $(`#${FilterValue}`);
    let $group = $row.closest('.filter-group');
    let $prevCondition = $row.prev('.condition-select');
    let $nextCondition = $row.next('.condition-select');

    if ($prevCondition.length) {
        $prevCondition.remove();
    } else if ($nextCondition.length) {
        $nextCondition.remove();
    }

    $row.remove();

    if ($group.find('.filter-row').length === 0) {
        $group.remove();
    }
});

//$('.FilterSearch').on('input', function () {
//    debugger;
   
//});

$(document).on("keydown input", ".FilterSearch", function (e) {
    if (e.key === "Enter") {
        e.preventDefault(); // Prevent form submission
    }
    var FilterID = $(this).data('value');
    let searchValue = $(this).val().toLowerCase();
    $(`#${FilterID} .dropdown-item`).each(function () {
        let text = $(this).text().toLowerCase();
        $(this).css('display', text.includes(searchValue) ? '' : 'none');
    });
});

window.renderFilterInput = renderFilterInput;